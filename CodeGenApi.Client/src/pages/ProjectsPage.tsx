import { Fragment, useEffect, useState, type FormEvent } from "react";
import { Link } from "react-router";
import { Button, Dropdown, Form, Modal } from "react-bootstrap";
import { projectsApi } from "../api/projectsApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import type { ProjectDto } from "../types/dto";

const avatarColors = [
    "linear-gradient(135deg,#7c6cff,#a855f7)", "linear-gradient(135deg,#a855f7,#ec4899)",
    "linear-gradient(135deg,#06b6d4,#7c6cff)", "linear-gradient(135deg,#f59e0b,#ec4899)",
    "linear-gradient(135deg,#10b981,#06b6d4)", "linear-gradient(135deg,#6366f1,#06b6d4)"
];

function colorFor(name: string) {
    let hash = 0;
    for (const ch of name) hash = (hash * 31 + ch.charCodeAt(0)) >>> 0;
    return avatarColors[hash % avatarColors.length];
}

const flowSteps = [
    ["boxes", "Entities"], ["list-columns", "Fields"], ["diagram-3", "Relationships"], ["code-slash", "Code"], ["database", "Database"]
];

function plural(count: number, one: string, many: string) {
    return `${count} ${count === 1 ? one : many}`;
}

// Projenin kod üretimine hazır olup olmadığını gösteren kontrol listesi.
// İlişki yalnızca birden fazla varlık varsa beklenir; tek varlıklı bir projede gerekmez.
function Readiness({ project: p }: { project: ProjectDto }) {
    const checks = [
        { ok: p.entityCount > 0, text: "Has entities" },
        { ok: p.entityCount > 0 && p.emptyEntityCount === 0,
          text: p.emptyEntityCount > 0 ? `${plural(p.emptyEntityCount, "entity has", "entities have")} no fields` : "Every entity has fields" },
        ...(p.entityCount > 1 ? [{ ok: p.relationCount > 0, text: "Relationships defined" }] : [])
    ];
    const done = checks.filter(c => c.ok).length;
    const percent = Math.round(done / checks.length * 100);
    const ready = done === checks.length;

    return (
        <div className="readiness">
            <div className="readiness-head">
                <span>{ready ? "Ready to generate" : "Readiness"}</span>
                <span className={ready ? "text-success" : "text-muted"}>{percent}%</span>
            </div>
            <div className="readiness-bar"><div className={ready ? "ready" : ""} style={{ width: `${percent}%` }}></div></div>
            <ul>
                {checks.map(c => (
                    <li key={c.text} className={c.ok ? "ok" : ""}>
                        <i className={`bi bi-${c.ok ? "check-circle-fill" : "circle"}`}></i>{c.text}
                    </li>
                ))}
            </ul>
        </div>
    );
}

export function ProjectsPage() {
    const [projects, setProjects] = useState<ProjectDto[] | null>(null);
    const { alert, showError, clearAlert } = useAlert();
    const { toast, confirm } = useFeedback();

    // Ekleme / düzenleme penceresi
    const [showForm, setShowForm] = useState(false);
    const [editing, setEditing] = useState<ProjectDto | null>(null);
    const [name, setName] = useState("");
    const [description, setDescription] = useState("");
    const [formError, setFormError] = useState<string | null>(null);

    async function load() {
        try {
            setProjects(await projectsApi.getAll());
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    useEffect(() => { load(); }, []);

    function openForm(project: ProjectDto | null) {
        setEditing(project);
        setName(project?.name ?? "");
        setDescription(project?.description ?? "");
        setFormError(null);
        setShowForm(true);
    }

    async function save(event: FormEvent) {
        event.preventDefault();
        const body = { name: name.trim(), description: description.trim() || null };
        try {
            if (editing) {
                await projectsApi.update(editing.id, body);
                toast("Project updated.");
            } else {
                await projectsApi.create(body);
                toast("Project created.");
            }
            setShowForm(false);
            await load();
        } catch (e) {
            setFormError(errorMessage(e));
        }
    }

    async function remove(project: ProjectDto) {
        const ok = await confirm(`Delete "${project.name}"?`,
            "All entities, fields and relationships of this project will be deleted. Databases created with Apply Schema are not touched.");
        if (!ok) return;
        try {
            await projectsApi.remove(project.id);
            toast("Project deleted.");
            await load();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    const total = (pick: (p: ProjectDto) => number) => projects?.reduce((sum, p) => sum + pick(p), 0);
    const summary = [
        { icon: "folder2-open", color: "", value: projects?.length, label: "Projects" },
        { icon: "boxes", color: "pink", value: total(p => p.entityCount), label: "Entities" },
        { icon: "list-columns", color: "cyan", value: total(p => p.propertyCount), label: "Fields" },
        { icon: "diagram-3", color: "green", value: total(p => p.relationCount), label: "Relationships" }
    ];

    return (
        <>
            <PageHeader large icon="stars" eyebrow="CodeGen Studio"
                        title="Turn your data model into a working API"
                        description="Define entities, fields and relationships. Get EF Core entities, CRUD controllers and a PostgreSQL schema."
                        actions={<Button variant="primary" onClick={() => openForm(null)}><i className="bi bi-plus-lg me-1"></i> New Project</Button>}>
                <div className="flow">
                    {flowSteps.map(([icon, text], i) => (
                        <Fragment key={text}>
                            <span><i className={`bi bi-${icon}`}></i>{text}</span>
                            {i < flowSteps.length - 1 && <i className="bi bi-chevron-right"></i>}
                        </Fragment>
                    ))}
                </div>
            </PageHeader>
            <AlertBox alert={alert} onClose={clearAlert} />

            <div className="row g-3 mb-4">
                {summary.map(s => (
                    <div className="col-6 col-lg-3" key={s.label}>
                        <div className="panel stat">
                            <div className={`icon ${s.color}`}><i className={`bi bi-${s.icon}`}></i></div>
                            <div><div className="value">{s.value ?? "–"}</div><div className="label">{s.label}</div></div>
                        </div>
                    </div>
                ))}
            </div>

            <div className="section-title"><h2>Your projects</h2></div>
            <div className="project-grid">
                {projects?.map(p => (
                    <div className="project-card" key={p.id}>
                        <div className="head">
                            <div className="avatar" style={{ background: colorFor(p.name) }}>{p.name.charAt(0).toUpperCase()}</div>
                            <div className="flex-grow-1 min-w-0">
                                <h3><Link to={`/projects/${p.id}/entities`}>{p.name}</Link></h3>
                                <small className="text-muted">
                                    Created {new Date(p.createdAt).toLocaleDateString("en-US", { day: "numeric", month: "short", year: "numeric" })}
                                </small>
                            </div>
                            <Dropdown align="end">
                                <Dropdown.Toggle as="button" bsPrefix="btn-icon" aria-label="Actions">
                                    <i className="bi bi-three-dots"></i>
                                </Dropdown.Toggle>
                                <Dropdown.Menu className="shadow-sm">
                                    <Dropdown.Item as="button" onClick={() => openForm(p)}><i className="bi bi-pencil me-2"></i>Edit</Dropdown.Item>
                                    <Dropdown.Item as="button" className="text-danger" onClick={() => remove(p)}><i className="bi bi-trash3 me-2"></i>Delete</Dropdown.Item>
                                </Dropdown.Menu>
                            </Dropdown>
                        </div>
                        <p className="desc">{p.description || <span className="fst-italic">No description</span>}</p>
                        <div className="stats">
                            <span className="tag primary"><i className="bi bi-boxes"></i>{plural(p.entityCount, "entity", "entities")}</span>
                            <span className="tag sky"><i className="bi bi-list-columns"></i>{plural(p.propertyCount, "field", "fields")}</span>
                            <span className="tag green"><i className="bi bi-diagram-3"></i>{plural(p.relationCount, "relationship", "relationships")}</span>
                            <span className="tag"><i className="bi bi-database"></i><span className="font-mono">{p.databaseName}</span></span>
                        </div>
                        <Readiness project={p} />
                        <div className="foot">
                            <Link className="btn btn-sm btn-light" to={`/projects/${p.id}/code`}><i className="bi bi-code-slash me-1"></i>Code</Link>
                            <Link className="btn btn-sm btn-primary" to={`/projects/${p.id}/entities`}>Open <i className="bi bi-arrow-right ms-1"></i></Link>
                        </div>
                    </div>
                ))}
                {projects && (
                    <button className="new-project-card" onClick={() => openForm(null)}>
                        <i className="bi bi-plus-circle"></i>{projects.length === 0 ? "Create your first project" : "New project"}
                    </button>
                )}
            </div>

            <Modal show={showForm} onHide={() => setShowForm(false)} centered>
                <Form onSubmit={save}>
                    <Modal.Header closeButton>
                        <Modal.Title>{editing ? "Edit Project" : "New Project"}</Modal.Title>
                    </Modal.Header>
                    <Modal.Body>
                        {formError && <div className="alert alert-danger py-2">{formError}</div>}
                        <Form.Group className="mb-3" controlId="projectName">
                            <Form.Label>Name</Form.Label>
                            <Form.Control value={name} onChange={e => setName(e.target.value)} maxLength={100}
                                          required autoFocus placeholder="e.g. Shop Demo" />
                            <Form.Text>Also used for the generated namespace and database name.</Form.Text>
                        </Form.Group>
                        <Form.Group controlId="projectDescription">
                            <Form.Label>Description <span className="text-muted fw-normal">(optional)</span></Form.Label>
                            <Form.Control as="textarea" rows={3} value={description} maxLength={500}
                                          onChange={e => setDescription(e.target.value)} placeholder="What is this API for?" />
                        </Form.Group>
                    </Modal.Body>
                    <Modal.Footer>
                        <Button variant="light" onClick={() => setShowForm(false)}>Cancel</Button>
                        <Button variant="primary" type="submit">{editing ? "Save Changes" : "Create Project"}</Button>
                    </Modal.Footer>
                </Form>
            </Modal>
        </>
    );
}
