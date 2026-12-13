import { useEffect, useRef, useState, type FormEvent } from "react";
import { Link } from "react-router";
import { entitiesApi } from "../api/entitiesApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { EmptyRow } from "../components/EmptyRow";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import { useProject } from "../context/ProjectContext";
import type { EntityDefinitionDto } from "../types/dto";

export function EntitiesPage() {
    const { projectId } = useProject();
    const [entities, setEntities] = useState<EntityDefinitionDto[] | null>(null);
    const [editing, setEditing] = useState<EntityDefinitionDto | null>(null);
    const [name, setName] = useState("");
    const nameInput = useRef<HTMLInputElement>(null);
    const { alert, showError, clearAlert } = useAlert();
    const { toast, confirm } = useFeedback();

    async function load() {
        try {
            setEntities(await entitiesApi.getByProject(projectId));
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    useEffect(() => { load(); }, [projectId]);

    function startEdit(entity: EntityDefinitionDto) {
        setEditing(entity);
        setName(entity.name);
        nameInput.current?.focus();
    }

    function resetForm() {
        setEditing(null);
        setName("");
    }

    async function save(event: FormEvent) {
        event.preventDefault();
        clearAlert();
        try {
            if (editing) {
                await entitiesApi.update(editing.id, { name: name.trim() });
                toast("Entity renamed.");
            } else {
                await entitiesApi.create(projectId, { name: name.trim() });
                toast("Entity added.");
            }
            resetForm();
            await load();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    async function remove(entity: EntityDefinitionDto) {
        const ok = await confirm(`Delete "${entity.name}"?`, "Its fields and every relationship it takes part in will be deleted too.");
        if (!ok) return;
        try {
            await entitiesApi.remove(entity.id);
            toast("Entity deleted.");
            if (editing?.id === entity.id) resetForm();
            await load();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    return (
        <>
            <PageHeader icon="boxes" eyebrow="Step 1 of 5" title="Entities"
                        description="Each entity becomes a C# class, a database table and a CRUD controller." />
            <AlertBox alert={alert} onClose={clearAlert} />

            <div className="row g-4">
                <div className="col-xl-4">
                    <div className="panel">
                        <div className="panel-header"><h2>{editing ? "Rename Entity" : "New Entity"}</h2></div>
                        <form className="panel-body" onSubmit={save}>
                            <label className="form-label" htmlFor="entityName">Name</label>
                            <input className="form-control" id="entityName" ref={nameInput} value={name} maxLength={60} required
                                   placeholder="e.g. Product" onChange={e => setName(e.target.value)} />
                            <div className="form-text mb-3">Use a singular PascalCase name. The table name is the plural form.</div>
                            <div className="d-flex gap-2">
                                <button className="btn btn-primary" type="submit">
                                    {editing ? <><i className="bi bi-check-lg me-1"></i>Save</> : <><i className="bi bi-plus-lg me-1"></i>Add Entity</>}
                                </button>
                                {editing && <button className="btn btn-light" type="button" onClick={resetForm}>Cancel</button>}
                            </div>
                        </form>
                    </div>
                </div>

                <div className="col-xl-8">
                    <div className="panel">
                        <div className="panel-header">
                            <h2>Entity list</h2>
                            <span className="hint">{entities ? `${entities.length} total` : ""}</span>
                        </div>
                        <div className="table-responsive">
                            <table className="table app-table">
                                <thead>
                                <tr>
                                    <th>Entity</th>
                                    <th>Fields</th>
                                    <th>Generated</th>
                                    <th className="text-end">Actions</th>
                                </tr>
                                </thead>
                                <tbody>
                                {entities?.length === 0 && <EmptyRow colSpan={4} icon="boxes" text="No entities yet. Add one on the left." />}
                                {entities?.map(e => (
                                    <tr key={e.id}>
                                        <td>
                                            <div className="d-flex align-items-center gap-2">
                                                <span className="tag primary"><i className="bi bi-box"></i></span>
                                                <Link className="fw-semibold text-decoration-none" to={`/projects/${projectId}/fields?entityId=${e.id}`}>{e.name}</Link>
                                            </div>
                                        </td>
                                        <td><span className="tag">{e.propertyCount} {e.propertyCount === 1 ? "field" : "fields"}</span></td>
                                        <td className="small text-muted"><span className="font-mono">{e.name}.cs</span> · table · CRUD controller</td>
                                        <td className="text-end text-nowrap">
                                            <Link className="btn btn-sm btn-light" to={`/projects/${projectId}/fields?entityId=${e.id}`}>
                                                <i className="bi bi-list-columns me-1"></i>Fields
                                            </Link>
                                            <button className="btn-icon" title="Rename" onClick={() => startEdit(e)}><i className="bi bi-pencil"></i></button>
                                            <button className="btn-icon danger" title="Delete" onClick={() => remove(e)}><i className="bi bi-trash3"></i></button>
                                        </td>
                                    </tr>
                                ))}
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </>
    );
}
