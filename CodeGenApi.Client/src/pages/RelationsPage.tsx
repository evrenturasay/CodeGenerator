import { useEffect, useState, type FormEvent } from "react";
import { entitiesApi } from "../api/entitiesApi";
import { relationsApi } from "../api/relationsApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { EmptyRow } from "../components/EmptyRow";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import { useProject } from "../context/ProjectContext";
import type { EntityDefinitionDto, RelationDefinitionDto, RelationType } from "../types/dto";

// Her ilişki tipi için formdaki etiketler ve örnekler.
const relationTypes: Record<RelationType, {
    label: string; ratio: string; first: string; second: string; connector: string; firstExample: string; secondExample: string;
}> = {
    OneToMany: { label: "One-to-many", ratio: "1 : N", first: "One", second: "Many", connector: "has many",
                 firstExample: "Category", secondExample: "Product" },
    OneToOne: { label: "One-to-one", ratio: "1 : 1", first: "One", second: "One (holds the foreign key)", connector: "has one",
                firstExample: "User", secondExample: "Profile" },
    ManyToMany: { label: "Many-to-many", ratio: "N : N", first: "Many", second: "Many", connector: "many to many",
                  firstExample: "Student", secondExample: "Course" }
};

export function RelationsPage() {
    const { projectId } = useProject();
    const [entities, setEntities] = useState<EntityDefinitionDto[]>([]);
    const [relations, setRelations] = useState<RelationDefinitionDto[] | null>(null);
    const [relationType, setRelationType] = useState<RelationType>("OneToMany");
    const [principalId, setPrincipalId] = useState<number | null>(null);
    const [dependentId, setDependentId] = useState<number | null>(null);
    const { alert, showError, showWarning, clearAlert } = useAlert();
    const { toast, confirm } = useFeedback();

    async function loadRelations() {
        try {
            setRelations(await relationsApi.getByProject(projectId));
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    useEffect(() => {
        entitiesApi.getByProject(projectId)
            .then(list => {
                setEntities(list);
                setPrincipalId(list[0]?.id ?? null);
                setDependentId(list[1]?.id ?? list[0]?.id ?? null);
                if (list.length < 2) showWarning("At least two entities are needed for a relationship.");
            })
            .catch(e => showError(errorMessage(e)));
        loadRelations();
    }, [projectId]);

    const principal = entities.find(e => e.id === principalId);
    const dependent = entities.find(e => e.id === dependentId);
    const type = relationTypes[relationType];

    async function add(event: FormEvent) {
        event.preventDefault();
        if (!principalId || !dependentId) return;
        clearAlert();
        try {
            await relationsApi.create(projectId, { principalEntityId: principalId, dependentEntityId: dependentId, relationType });
            toast("Relationship added.");
            await loadRelations();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    async function remove(r: RelationDefinitionDto) {
        const removed = r.relationType === "ManyToMany"
            ? `The join table ${r.joinTableName} is removed as well.`
            : `The foreign key ${r.foreignKeyName} is removed as well.`;
        const ok = await confirm("Delete relationship?",
            `${r.principalEntityName} ${relationTypes[r.relationType].ratio} ${r.dependentEntityName}. ${removed}`);
        if (!ok) return;
        try {
            await relationsApi.remove(r.id);
            toast("Relationship deleted.");
            await loadRelations();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    return (
        <>
            <PageHeader icon="diagram-3" eyebrow="Step 3 of 5" title="Relationships"
                        description="Links between entities: one-to-many, one-to-one or many-to-many. Foreign keys and join tables are added automatically." />
            <AlertBox alert={alert} onClose={clearAlert} />

            <div className="row g-4">
                <div className="col-xl-4">
                    <div className="panel">
                        <div className="panel-header"><h2>New relationship</h2></div>
                        <form className="panel-body" onSubmit={add}>
                            <div className="mb-3">
                                <label className="form-label">Type</label>
                                <div className="btn-group w-100" role="group" aria-label="Relationship type">
                                    {(Object.keys(relationTypes) as RelationType[]).map(t => (
                                        <button key={t} type="button" title={relationTypes[t].label}
                                                className={`btn btn-sm ${relationType === t ? "btn-primary" : "btn-outline-secondary"}`}
                                                onClick={() => setRelationType(t)}>
                                            {relationTypes[t].ratio}
                                        </button>
                                    ))}
                                </div>
                                <div className="form-text">{type.label}</div>
                            </div>
                            <div className="mb-3">
                                <label className="form-label" htmlFor="principal">{type.first} <span className="tag ms-1">{type.ratio.split(" : ")[0]}</span></label>
                                <select className="form-select" id="principal" value={principalId ?? ""}
                                        onChange={e => setPrincipalId(Number(e.target.value))}>
                                    {entities.map(e => <option key={e.id} value={e.id}>{e.name}</option>)}
                                </select>
                                <div className="form-text">e.g. {type.firstExample}</div>
                            </div>
                            <div className="text-center text-muted mb-2"><i className="bi bi-arrow-down"></i> {type.connector}</div>
                            <div className="mb-3">
                                <label className="form-label" htmlFor="dependent">{type.second} <span className="tag ms-1">{type.ratio.split(" : ")[1]}</span></label>
                                <select className="form-select" id="dependent" value={dependentId ?? ""}
                                        onChange={e => setDependentId(Number(e.target.value))}>
                                    {entities.map(e => <option key={e.id} value={e.id}>{e.name}</option>)}
                                </select>
                                <div className="form-text">e.g. {type.secondExample}</div>
                            </div>
                            <div className="panel p-3 mb-3 small">
                                {principal && dependent ? (
                                    <>
                                        <div className="text-muted mb-1">Will add</div>
                                        {relationType === "ManyToMany" ? (
                                            <>A join table with <code>{principal.name}Id</code> and <code>{dependent.name}Id</code></>
                                        ) : (
                                            <>
                                                <code>{dependent.name}.{principal.name}Id</code> <span className="text-muted">→</span> <code>{principal.name}.Id</code>
                                                {relationType === "OneToOne" && <span className="tag ms-1">unique</span>}
                                            </>
                                        )}
                                    </>
                                ) : <span className="text-muted">Select two entities.</span>}
                            </div>
                            <button className="btn btn-primary w-100" type="submit" disabled={entities.length < 2}>
                                <i className="bi bi-plus-lg me-1"></i>Add Relationship
                            </button>
                        </form>
                    </div>
                </div>

                <div className="col-xl-8">
                    <div className="panel">
                        <div className="panel-header">
                            <h2>Relationship list</h2>
                            <span className="hint">{relations ? `${relations.length} total` : ""}</span>
                        </div>
                        <div className="table-responsive">
                            <table className="table app-table">
                                <thead>
                                <tr>
                                    <th>Relationship</th>
                                    <th>Foreign key / join table</th>
                                    <th className="text-end">Actions</th>
                                </tr>
                                </thead>
                                <tbody>
                                {relations?.length === 0 && <EmptyRow colSpan={3} icon="diagram-3" text="No relationships yet." />}
                                {relations?.map(r => (
                                    <tr key={r.id}>
                                        <td>
                                            <div className="relation-visual">
                                                <span className="entity-pill">{r.principalEntityName}</span>
                                                <span className="line" title={relationTypes[r.relationType].label}>{relationTypes[r.relationType].ratio}</span>
                                                <span className="entity-pill">{r.dependentEntityName}</span>
                                            </div>
                                        </td>
                                        <td>
                                            {r.relationType === "ManyToMany"
                                                ? <><code>{r.joinTableName}</code> <span className="tag ms-1">join table</span></>
                                                : <><code>{r.dependentEntityName}.{r.foreignKeyName}</code>
                                                    {r.relationType === "OneToOne" && <span className="tag ms-1">unique</span>}</>}
                                        </td>
                                        <td className="text-end">
                                            <button className="btn-icon danger" title="Delete" onClick={() => remove(r)}><i className="bi bi-trash3"></i></button>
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
