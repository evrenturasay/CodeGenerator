import { useEffect, useRef, useState, type FormEvent } from "react";
import { Link, useSearchParams } from "react-router";
import { entitiesApi } from "../api/entitiesApi";
import { propertiesApi } from "../api/propertiesApi";
import { relationsApi } from "../api/relationsApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import { useProject } from "../context/ProjectContext";
import {
    propertyDataTypes,
    type EntityDefinitionDto,
    type PropertyDataType,
    type PropertyDefinitionDto,
    type RelationDefinitionDto
} from "../types/dto";

interface FieldForm {
    name: string;
    dataType: PropertyDataType;
    maxLength: string;
    isRequired: boolean;
    isUnique: boolean;
}

const emptyForm: FieldForm = { name: "", dataType: "String", maxLength: "", isRequired: false, isUnique: false };

function Check({ value }: { value: boolean }) {
    return value
        ? <i className="bi bi-check-circle-fill check-yes"></i>
        : <i className="bi bi-dash-circle check-no"></i>;
}

export function FieldsPage() {
    const { projectId } = useProject();
    const [searchParams, setSearchParams] = useSearchParams();
    const requestedEntityId = Number(searchParams.get("entityId")) || null;

    const [entities, setEntities] = useState<EntityDefinitionDto[] | null>(null);
    const [fields, setFields] = useState<PropertyDefinitionDto[]>([]);
    const [relations, setRelations] = useState<RelationDefinitionDto[]>([]);
    const [form, setForm] = useState<FieldForm>(emptyForm);
    const [editingId, setEditingId] = useState<number | null>(null);
    const nameInput = useRef<HTMLInputElement>(null);
    const { alert, showError, clearAlert } = useAlert();
    const { toast, confirm } = useFeedback();

    // Adreste geçerli bir entityId yoksa ilk entity seçilir.
    const entityId = entities?.some(e => e.id === requestedEntityId) ? requestedEntityId : entities?.[0]?.id ?? null;
    const currentEntity = entities?.find(e => e.id === entityId);

    async function loadEntities() {
        try {
            setEntities(await entitiesApi.getByProject(projectId));
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    async function loadFields(id: number) {
        try {
            const [properties, projectRelations] = await Promise.all([
                propertiesApi.getByEntity(id),
                relationsApi.getByProject(projectId)
            ]);
            setFields(properties);
            setRelations(projectRelations);
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    useEffect(() => { loadEntities(); }, [projectId]);
    useEffect(() => { if (entityId) loadFields(entityId); }, [entityId]);

    function selectEntity(id: number) {
        setSearchParams({ entityId: String(id) }, { replace: true });
        clearAlert();
        resetForm();
    }

    function update<K extends keyof FieldForm>(key: K, value: FieldForm[K]) {
        setForm(f => {
            const next = { ...f, [key]: value };
            // Max length yalnızca String alanlar için geçerli.
            if (next.dataType !== "String") next.maxLength = "";
            return next;
        });
    }

    function startEdit(field: PropertyDefinitionDto) {
        setEditingId(field.id);
        setForm({
            name: field.name,
            dataType: field.dataType,
            maxLength: field.maxLength?.toString() ?? "",
            isRequired: field.isRequired,
            isUnique: field.isUnique
        });
        nameInput.current?.focus();
    }

    function resetForm() {
        setEditingId(null);
        setForm(emptyForm);
    }

    async function refresh() {
        if (entityId) await Promise.all([loadFields(entityId), loadEntities()]);
    }

    async function save(event: FormEvent) {
        event.preventDefault();
        if (!entityId) return;
        clearAlert();
        const body = {
            name: form.name.trim(),
            dataType: form.dataType,
            isRequired: form.isRequired,
            maxLength: form.maxLength ? parseInt(form.maxLength, 10) : null,
            isUnique: form.isUnique
        };
        try {
            if (editingId) {
                await propertiesApi.update(editingId, body);
                toast("Field updated.");
            } else {
                await propertiesApi.create(entityId, body);
                toast("Field added.");
            }
            resetForm();
            await refresh();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    async function remove(field: PropertyDefinitionDto) {
        if (!await confirm(`Delete "${field.name}"?`, "The field is removed from the entity.")) return;
        try {
            await propertiesApi.remove(field.id);
            toast("Field deleted.");
            if (editingId === field.id) resetForm();
            await refresh();
        } catch (e) {
            showError(errorMessage(e));
        }
    }

    // Id ve ilişkiden gelen FK alanları otomatik eklenir; burada sadece bilgi olarak gösterilir.
    // Çoka-çok ilişkiler varlığa kolon eklemez (bağlantı ara tablodadır); yalnızca 1-N ve 1-1 yabancı anahtar ekler.
    const foreignKeys = relations.filter(r => r.dependentEntityId === entityId && r.relationType !== "ManyToMany");

    return (
        <>
            <PageHeader icon="list-columns" eyebrow="Step 2 of 5" title="Fields"
                        description={<>Fields become C# properties and table columns. <code>Id</code> and foreign keys are added automatically.</>} />
            <AlertBox alert={alert} onClose={clearAlert} />

            <div className="row g-4">
                <div className="col-xl-3">
                    <div className="panel">
                        <div className="panel-header"><h2>Entities</h2></div>
                        <div className="p-2 entity-list">
                            {entities?.length === 0 && (
                                <div className="empty-state py-4">
                                    <i className="bi bi-boxes"></i><div>No entities yet.</div>
                                    <Link className="btn btn-sm btn-primary mt-2" to={`/projects/${projectId}/entities`}>Add an entity</Link>
                                </div>
                            )}
                            {entities?.map(e => (
                                <button type="button" key={e.id} className={`item${e.id === entityId ? " active" : ""}`} onClick={() => selectEntity(e.id)}>
                                    <span><i className="bi bi-box me-2"></i>{e.name}</span>
                                    <span className="tag">{e.propertyCount}</span>
                                </button>
                            ))}
                        </div>
                    </div>
                </div>

                {currentEntity && (
                    <div className="col-xl-9">
                        <div className="panel mb-4">
                            <div className="panel-header">
                                <h2>{editingId ? "Edit Field" : "New Field"}</h2>
                                <span className="hint">Entity: {currentEntity.name}</span>
                            </div>
                            <form className="panel-body" onSubmit={save}>
                                <div className="row g-3 align-items-end">
                                    <div className="col-md-5">
                                        <label className="form-label" htmlFor="fieldName">Name</label>
                                        <input className="form-control" id="fieldName" ref={nameInput} value={form.name} maxLength={60} required
                                               placeholder="e.g. Price" onChange={e => update("name", e.target.value)} />
                                    </div>
                                    <div className="col-md-4">
                                        <label className="form-label" htmlFor="dataType">Type</label>
                                        <select className="form-select" id="dataType" value={form.dataType}
                                                onChange={e => update("dataType", e.target.value as PropertyDataType)}>
                                            {propertyDataTypes.map(t => <option key={t}>{t}</option>)}
                                        </select>
                                    </div>
                                    <div className="col-md-3">
                                        <label className="form-label" htmlFor="maxLength">Max length</label>
                                        <input className="form-control" id="maxLength" type="number" min={1} max={10000} placeholder="—"
                                               disabled={form.dataType !== "String"} value={form.maxLength}
                                               onChange={e => update("maxLength", e.target.value)} />
                                    </div>
                                </div>
                                <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mt-3">
                                    <div className="d-flex gap-4">
                                        <div className="form-check form-switch mb-0">
                                            <input className="form-check-input" type="checkbox" id="isRequired" checked={form.isRequired}
                                                   onChange={e => update("isRequired", e.target.checked)} />
                                            <label className="form-check-label" htmlFor="isRequired">Required</label>
                                        </div>
                                        <div className="form-check form-switch mb-0">
                                            <input className="form-check-input" type="checkbox" id="isUnique" checked={form.isUnique}
                                                   onChange={e => update("isUnique", e.target.checked)} />
                                            <label className="form-check-label" htmlFor="isUnique">Unique</label>
                                        </div>
                                    </div>
                                    <div className="d-flex gap-2">
                                        {editingId && <button className="btn btn-light" type="button" onClick={resetForm}>Cancel</button>}
                                        <button className="btn btn-primary" type="submit">
                                            {editingId ? <><i className="bi bi-check-lg me-1"></i>Save</> : <><i className="bi bi-plus-lg me-1"></i>Add Field</>}
                                        </button>
                                    </div>
                                </div>
                            </form>
                        </div>

                        <div className="panel">
                            <div className="panel-header">
                                <h2>Columns</h2>
                                <span className="hint">Gray rows are generated automatically</span>
                            </div>
                            <div className="table-responsive">
                                <table className="table app-table">
                                    <thead>
                                    <tr>
                                        <th>Name</th>
                                        <th>Type</th>
                                        <th className="text-center">Required</th>
                                        <th>Max length</th>
                                        <th className="text-center">Unique</th>
                                        <th className="text-end">Actions</th>
                                    </tr>
                                    </thead>
                                    <tbody>
                                    <tr className="row-auto">
                                        <td><i className="bi bi-key me-2 text-warning"></i>Id</td>
                                        <td><span className="type-chip">Int</span></td>
                                        <td className="text-center"><Check value /></td>
                                        <td></td>
                                        <td className="text-center"><Check value /></td>
                                        <td className="text-end"><span className="tag amber">primary key</span></td>
                                    </tr>
                                    {foreignKeys.map(r => (
                                        <tr className="row-auto" key={`fk-${r.id}`}>
                                            <td><i className="bi bi-link-45deg me-2 text-info"></i>{r.foreignKeyName}</td>
                                            <td><span className="type-chip">Int</span></td>
                                            <td className="text-center"><Check value /></td>
                                            <td></td>
                                            <td className="text-center"><Check value={r.relationType === "OneToOne"} /></td>
                                            <td className="text-end"><span className="tag sky">FK → {r.principalEntityName}</span></td>
                                        </tr>
                                    ))}
                                    {fields.map(p => (
                                        <tr key={p.id}>
                                            <td className="fw-medium">{p.name}</td>
                                            <td><span className="type-chip">{p.dataType}</span></td>
                                            <td className="text-center"><Check value={p.isRequired} /></td>
                                            <td>{p.maxLength ?? <span className="text-muted">—</span>}</td>
                                            <td className="text-center"><Check value={p.isUnique} /></td>
                                            <td className="text-end text-nowrap">
                                                <button className="btn-icon" title="Edit" onClick={() => startEdit(p)}><i className="bi bi-pencil"></i></button>
                                                <button className="btn-icon danger" title="Delete" onClick={() => remove(p)}><i className="bi bi-trash3"></i></button>
                                            </td>
                                        </tr>
                                    ))}
                                    {fields.length === 0 && (
                                        <tr><td colSpan={6} className="text-center text-muted small py-3">No custom fields yet. Add one above.</td></tr>
                                    )}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </>
    );
}
