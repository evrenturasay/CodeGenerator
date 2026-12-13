import { useEffect, useState } from "react";
import { databaseApi } from "../api/databaseApi";
import { errorMessage } from "../api/http";
import { PageHeader } from "../components/PageHeader";
import { useProject } from "../context/ProjectContext";
import type { DatabaseConnectionRequest, DatabaseOperationResult } from "../types/dto";

type Action = "test" | "apply";

export function DatabasePage() {
    const { projectId, project } = useProject();
    const [connection, setConnection] = useState<DatabaseConnectionRequest>({
        host: "localhost", port: 5432, database: "", username: "postgres", password: ""
    });
    const [running, setRunning] = useState<Action | null>(null);
    const [result, setResult] = useState<DatabaseOperationResult | null>(null);

    // Veritabanı adı varsayılan olarak projenin önerdiği addır.
    useEffect(() => {
        if (project) setConnection(c => ({ ...c, database: project.databaseName }));
    }, [project]);

    function update<K extends keyof DatabaseConnectionRequest>(key: K, value: DatabaseConnectionRequest[K]) {
        setConnection(c => ({ ...c, [key]: value }));
    }

    async function run(action: Action) {
        setResult(null);
        setRunning(action);
        const body = { ...connection, host: connection.host.trim(), database: connection.database.trim(), username: connection.username.trim() };
        try {
            setResult(action === "test" ? await databaseApi.test(body) : await databaseApi.apply(projectId, body));
        } catch (e) {
            setResult({ success: false, message: errorMessage(e), tables: [] });
        } finally {
            setRunning(null);
        }
    }

    const spinner = <><span className="spinner-border spinner-border-sm me-1"></span>Working...</>;

    return (
        <>
            <PageHeader icon="database" eyebrow="Step 5 of 5" title="Database"
                        description="Create the tables of this project on a PostgreSQL server." />

            <div className="row g-4">
                <div className="col-lg-7">
                    <div className="panel">
                        <div className="panel-header">
                            <h2><i className="bi bi-hdd-network me-2 text-primary"></i>Target PostgreSQL server</h2>
                        </div>
                        <form className="panel-body" onSubmit={e => e.preventDefault()}>
                            <div className="row g-3">
                                <div className="col-md-8">
                                    <label className="form-label" htmlFor="host">Server</label>
                                    <input className="form-control" id="host" value={connection.host} required
                                           onChange={e => update("host", e.target.value)} />
                                </div>
                                <div className="col-md-4">
                                    <label className="form-label" htmlFor="port">Port</label>
                                    <input className="form-control" id="port" type="number" min={1} max={65535} required
                                           value={connection.port} onChange={e => update("port", Number(e.target.value))} />
                                </div>
                                <div className="col-12">
                                    <label className="form-label" htmlFor="database">Database name</label>
                                    <div className="input-group">
                                        <span className="input-group-text bg-white"><i className="bi bi-database"></i></span>
                                        <input className="form-control font-mono" id="database" value={connection.database} required
                                               onChange={e => update("database", e.target.value)} />
                                    </div>
                                    <div className="form-text">Created automatically if it does not exist.</div>
                                </div>
                                <div className="col-md-6">
                                    <label className="form-label" htmlFor="username">Username</label>
                                    <input className="form-control" id="username" value={connection.username} required
                                           onChange={e => update("username", e.target.value)} />
                                </div>
                                <div className="col-md-6">
                                    <label className="form-label" htmlFor="password">Password</label>
                                    <input className="form-control" id="password" type="password" autoComplete="off"
                                           value={connection.password} onChange={e => update("password", e.target.value)} />
                                </div>
                            </div>
                            <div className="d-flex gap-2 mt-4">
                                <button className="btn btn-light" type="button" disabled={running !== null} onClick={() => run("test")}>
                                    {running === "test" ? spinner : <><i className="bi bi-plug me-1"></i>Test Connection</>}
                                </button>
                                <button className="btn btn-primary" type="button" disabled={running !== null} onClick={() => run("apply")}>
                                    {running === "apply" ? spinner : <><i className="bi bi-play-fill me-1"></i>Apply Schema</>}
                                </button>
                            </div>
                        </form>
                    </div>

                    {result && (
                        <div className="mt-3">
                            <div className={`result-box ${result.success ? "success" : "error"}`}>
                                <i className={`bi bi-${result.success ? "check-circle-fill" : "x-circle-fill"}`}></i>
                                <div>
                                    <div className="fw-medium">{result.message}</div>
                                    {result.tables.length > 0 && (
                                        <div className="d-flex flex-wrap gap-1 mt-2">
                                            {result.tables.map(t => <span key={t} className="tag green font-mono"><i className="bi bi-table"></i>{t}</span>)}
                                        </div>
                                    )}
                                </div>
                            </div>
                        </div>
                    )}
                </div>

                <div className="col-lg-5">
                    <div className="panel">
                        <div className="panel-header"><h2>How it works</h2></div>
                        <div className="panel-body">
                            <ul className="info-list">
                                <li><i className="bi bi-1-circle"></i><div><strong>Test Connection</strong> checks that the server is reachable with these credentials.</div></li>
                                <li><i className="bi bi-2-circle"></i><div><strong>Apply Schema</strong> creates the database if needed and runs the generated <code>schema.sql</code>.</div></li>
                                <li><i className="bi bi-arrow-repeat"></i><div>The script is idempotent: running it again does not duplicate tables.</div></li>
                                <li><i className="bi bi-shield-lock"></i><div>The password is used only for this request and is never stored.</div></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </>
    );
}
