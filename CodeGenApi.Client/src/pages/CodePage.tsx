import { useEffect, useMemo, useState } from "react";
import hljs from "highlight.js/lib/core";
import csharp from "highlight.js/lib/languages/csharp";
import json from "highlight.js/lib/languages/json";
import sql from "highlight.js/lib/languages/sql";
import xml from "highlight.js/lib/languages/xml";
import { codeApi } from "../api/codeApi";
import { errorMessage } from "../api/http";
import { AlertBox, useAlert } from "../components/AlertBox";
import { PageHeader } from "../components/PageHeader";
import { useFeedback } from "../context/FeedbackContext";
import { useProject } from "../context/ProjectContext";
import type { GeneratedFile } from "../types/dto";

hljs.registerLanguage("csharp", csharp);
hljs.registerLanguage("json", json);
hljs.registerLanguage("sql", sql);
hljs.registerLanguage("xml", xml);

// Dosya uzantısına göre ikon, renk ve vurgulama dili.
function fileInfo(path: string) {
    if (path.endsWith(".cs")) return { icon: "filetype-cs", color: "#7c3aed", lang: "csharp" };
    if (path.endsWith(".json")) return { icon: "filetype-json", color: "#d97706", lang: "json" };
    if (path.endsWith(".sql")) return { icon: "filetype-sql", color: "#0ea5e9", lang: "sql" };
    if (path.endsWith(".csproj")) return { icon: "filetype-xml", color: "#16a34a", lang: "xml" };
    return { icon: "file-earmark-text", color: "#6b7385", lang: null };
}

export function CodePage() {
    const { projectId } = useProject();
    const [files, setFiles] = useState<GeneratedFile[]>([]);
    const [selected, setSelected] = useState(-1);
    const { alert, showError, clearAlert } = useAlert();
    const { toast } = useFeedback();

    async function load(showToast = false) {
        clearAlert();
        try {
            const result = await codeApi.generate(projectId);
            setFiles(result);
            const program = result.findIndex(f => f.path.endsWith("Program.cs"));
            setSelected(result.length === 0 ? -1 : program === -1 ? 0 : program);
            if (showToast) toast("Code regenerated.");
        } catch (e) {
            setFiles([]);
            setSelected(-1);
            showError(errorMessage(e));
        }
    }

    useEffect(() => { load(); }, [projectId]);

    // Dosyaları klasörlerine göre gruplar (kök dosyalar önce).
    const groups = useMemo(() => {
        const map = new Map<string, { name: string; index: number }[]>();
        files.forEach((f, index) => {
            const slash = f.path.lastIndexOf("/");
            const folder = slash === -1 ? "" : f.path.substring(0, slash);
            if (!map.has(folder)) map.set(folder, []);
            map.get(folder)!.push({ name: f.path.substring(slash + 1), index });
        });
        return [...map.entries()].sort(([a], [b]) => a.localeCompare(b));
    }, [files]);

    const file = files[selected];
    const highlighted = useMemo(() => {
        if (!file) return "";
        const lang = fileInfo(file.path).lang;
        return lang ? hljs.highlight(file.content, { language: lang }).value : hljs.highlightAuto(file.content).value;
    }, [file]);

    const lineCount = files.reduce((sum, f) => sum + f.content.split("\n").length, 0);

    // Üretilen dosyalardan istatistikler: türlere göre dosya sayısı, CRUD uç nokta sayısı ve toplam boyut.
    const stats = useMemo(() => {
        const count = (folder: string) => files.filter(f => f.path.startsWith(folder)).length;
        const controllers = count("Controllers/");
        const bytes = files.reduce((sum, f) => sum + new Blob([f.content]).size, 0);
        return [
            { icon: "file-earmark-code", color: "primary", label: "files", value: files.length },
            { icon: "text-paragraph", color: "primary", label: "lines", value: lineCount.toLocaleString("en-US") },
            { icon: "boxes", color: "sky", label: "entities", value: count("Entities/") },
            { icon: "braces", color: "sky", label: "controllers", value: controllers },
            // Her controller 5 uç nokta içerir: GET (liste), GET/{id}, POST, PUT/{id}, DELETE/{id}.
            { icon: "lightning-charge", color: "green", label: "CRUD endpoints", value: controllers * 5 },
            { icon: "hdd", color: "amber", label: "KB", value: (bytes / 1024).toFixed(1) }
        ];
    }, [files, lineCount]);

    async function copy() {
        if (!file) return;
        await navigator.clipboard.writeText(file.content);
        toast("Copied to clipboard.");
    }

    return (
        <>
            <PageHeader icon="code-slash" eyebrow="Step 4 of 5" title="Code Preview"
                        description={files.length > 0
                            ? `${files.length} files · ${lineCount.toLocaleString("en-US")} lines generated from your model.`
                            : "Generated ASP.NET Core Web API with EF Core entities and a PostgreSQL schema."}
                        actions={<>
                            <button className="btn btn-light" onClick={() => load(true)}><i className="bi bi-arrow-clockwise me-1"></i>Regenerate</button>
                            <a className={`btn btn-primary${files.length === 0 ? " disabled" : ""}`} href={codeApi.zipUrl(projectId)}>
                                <i className="bi bi-download me-1"></i>Download ZIP
                            </a>
                        </>} />
            <AlertBox alert={alert} onClose={clearAlert} />

            {files.length > 0 && (
                <div className="code-stats">
                    {stats.map(s => (
                        <span key={s.label} className={`tag ${s.color}`}>
                            <i className={`bi bi-${s.icon}`}></i><b>{s.value}</b> {s.label}
                        </span>
                    ))}
                </div>
            )}

            <div className="panel code-layout">
                <div className="file-tree">
                    {groups.map(([folder, items]) => (
                        <div key={folder}>
                            <div className="folder"><i className={`bi bi-folder2${folder ? "" : "-open"}`}></i>{folder || "Project root"}</div>
                            {items.map(f => {
                                const info = fileInfo(f.name);
                                return (
                                    <button type="button" key={f.index} className={`file${f.index === selected ? " active" : ""}`}
                                            onClick={() => setSelected(f.index)}>
                                        <i className={`bi bi-${info.icon}`} style={{ color: info.color }}></i>{f.name}
                                    </button>
                                );
                            })}
                        </div>
                    ))}
                </div>
                <div className="code-pane">
                    <div className="code-toolbar">
                        <span className="font-mono text-truncate">{file?.path}</span>
                        <button className="btn btn-sm btn-light" disabled={!file} onClick={copy}><i className="bi bi-clipboard me-1"></i>Copy</button>
                    </div>
                    <pre className="code-view"><code className="hljs" dangerouslySetInnerHTML={{ __html: highlighted }}></code></pre>
                </div>
            </div>
        </>
    );
}
