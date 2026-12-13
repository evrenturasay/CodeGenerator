import { useEffect, useState, type FormEvent } from "react";
import { entitiesApi } from "../api/entitiesApi";
import { relationsApi } from "../api/relationsApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { EmptyRow } from "../components/EmptyRow";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import { useProject } from "../context/ProjectContext";
import type { EntityDefinitionDto, RelationDefinitionDto } from "../types/dto";

export function RelationsPage() {
    const { projectId } = useProject();
    const [entities, setEntities] = useState<EntityDefinitionDto[]>([]);
    const [relations, setRelations] = useState<RelationDefinitionDto[] | null>(null);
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

    async function add(event: FormEvent) {
        event.preventDefault();
        if (!principalId || !dependentId) return;
        clearAlert();
        try {
            await relationsApi.create(projectId, { principalEntityId: principalId, dependentEntityId: dependentId });
            toast("Relationship added.");
            await loadRelations();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    async function remove(r: RelationDefinitionDto) {
        const ok = await confirm("Delete relationship?",
            `${r.principalEntityName} → ${r.dependentEntityName}. The foreign key ${r.foreignKeyName} is removed as well.`);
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
                        description='One-to-many links between entities. A foreign key is added to the "many" side automatically.' />
            <AlertBox alert={alert} onClose={clearAlert} />

            <div className="row g-4">
                <div className="col-xl-4">
                    <div className="panel">
                        <div className="panel-header"><h2>New relationship</h2></div>
                        <form className="panel-body" onSubmit={add}>
                            <div className="mb-3">
                                <label className="form-label" htmlFor="principal">One <span className="tag ms-1">1</span></label>
                                <select className="form-select" id="principal" value={principalId ?? ""}
                                        onChange={e => setPrincipalId(Number(e.target.value))}>
                                    {entities.map(e => <option key={e.id} value={e.id}>{e.name}</option>)}
                                </select>
                                <div className="form-text">e.g. Category</div>
                            </div>
                            <div className="text-center text-muted mb-2"><i className="bi bi-arrow-down"></i> has many</div>
                            <div className="mb-3">
                                <label className="form-label" htmlFor="dependent">Many <span className="tag ms-1">N</span></label>
                                <select className="form-select" id="dependent" value={dependentId ?? ""}
                                        onChange={e => setDependentId(Number(e.target.value))}>
                                    {entities.map(e => <option key={e.id} value={e.id}>{e.name}</option>)}
                                </select>
                                <div className="form-text">e.g. Product</div>
                            </div>
                            <div className="panel p-3 mb-3 small">
                                {principal && dependent ? (
                                    <>
                                        <div className="text-muted mb-1">Will add</div>
                                        <code>{dependent.name}.{principal.name}Id</code> <span className="text-muted">→</span> <code>{principal.name}.Id</code>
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
                                    <th>Foreign key</th>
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
                                                <span className="line">1 : N</span>
                                                <span className="entity-pill">{r.dependentEntityName}</span>
                                            </div>
                                        </td>
                                        <td><code>{r.dependentEntityName}.{r.foreignKeyName}</code></td>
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
