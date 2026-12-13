import { useEffect, useState } from "react";
import { Link, NavLink, Outlet, useLocation, useMatch } from "react-router";
import { projectsApi } from "../api/projectsApi";
import { errorMessage } from "../api/http";
import { ProjectContext } from "../context/ProjectContext";
import { ThemeToggle } from "./ThemeToggle";
import type { ProjectDto } from "../types/dto";

// Proje adımları: menüde numaralı gösterilir, proje seçilmeden pasiftir.
export const projectSteps = [
    { key: "entities", text: "Entities", icon: "boxes" },
    { key: "fields", text: "Fields", icon: "list-columns" },
    { key: "relations", text: "Relationships", icon: "diagram-3" },
    { key: "code", text: "Code Preview", icon: "code-slash" },
    { key: "database", text: "Database", icon: "database" }
];

// Tüm sayfaların ortak iskeleti: sol menü, üst çubuk ve sayfa içeriği (Outlet).
export function Layout() {
    const match = useMatch("/projects/:projectId/:step");
    const projectId = match ? Number(match.params.projectId) : null;
    const activeStep = match?.params.step ?? null;

    const [project, setProject] = useState<ProjectDto | null>(null);
    const [loadError, setLoadError] = useState<string | null>(null);
    const location = useLocation();

    // Adresteki proje değişince projeyi yükler.
    useEffect(() => {
        setLoadError(null);
        if (projectId === null || Number.isNaN(projectId)) {
            setProject(null);
            return;
        }
        let cancelled = false;
        projectsApi.getById(projectId)
            .then(p => { if (!cancelled) setProject(p); })
            .catch(e => { if (!cancelled) { setProject(null); setLoadError(errorMessage(e)); } });
        return () => { cancelled = true; };
    }, [projectId]);

    // Sayfa değişince mobil menüyü kapatır.
    useEffect(() => { document.body.classList.remove("sidebar-open"); }, [location.pathname]);

    const currentStep = projectSteps.find(s => s.key === activeStep);

    // Tarayıcı sekmesinin başlığı: "Fields · CodeGen Studio" gibi.
    useEffect(() => {
        document.title = `${currentStep?.text ?? "Projects"} · CodeGen Studio`;
    }, [currentStep]);

    return (
        <ProjectContext.Provider value={{ projectId, project }}>
            <div className="app">
                <aside className="sidebar">
                    <Link className="brand" to="/">
                        <img className="logo" src="/logo-light.png" alt="CodeGen Studio" />
                        <span><strong>CodeGen <em>Studio</em></strong><small>Model · Generate · Deploy</small></span>
                    </Link>

                    <div className="nav-section">Workspace</div>
                    <NavLink className="nav-link" to="/" end>
                        <i className="bi bi-grid"></i><span>Projects</span>
                    </NavLink>

                    <div className="nav-section">Project</div>
                    {project ? (
                        <div className="project-box">
                            <div className="label">Current project</div>
                            <div className="name">{project.name}</div>
                            <div className="meta"><i className="bi bi-database"></i> {project.databaseName}</div>
                        </div>
                    ) : (
                        <div className="project-box empty">
                            <div className="label">No project selected</div>
                            <div className="meta">Open a project to start modelling.</div>
                        </div>
                    )}

                    {projectSteps.map((step, i) => projectId ? (
                        <NavLink key={step.key} className="nav-link" to={`/projects/${projectId}/${step.key}`}>
                            <span className="step">{i + 1}</span><i className={`bi bi-${step.icon}`}></i><span>{step.text}</span>
                        </NavLink>
                    ) : (
                        <span key={step.key} className="nav-link disabled">
                            <span className="step">{i + 1}</span><i className={`bi bi-${step.icon}`}></i><span>{step.text}</span>
                        </span>
                    ))}

                    <div className="sidebar-footer">
                        <div className="stack"><span>.NET 10</span><span>EF Core</span><span>PostgreSQL</span><span>React</span></div>
                        <div>© CodeGen Studio</div>
                    </div>
                </aside>
                <div className="sidebar-backdrop" onClick={() => document.body.classList.remove("sidebar-open")}></div>

                <div className="main">
                    <header className="topbar">
                        <button className="btn-icon" id="menuToggle" aria-label="Menu"
                                onClick={() => document.body.classList.toggle("sidebar-open")}>
                            <i className="bi bi-list"></i>
                        </button>
                        <nav className="breadcrumb-trail">
                            <Link to="/">Projects</Link>
                            {project && <><i className="bi bi-chevron-right"></i><span>{project.name}</span></>}
                            {currentStep && <><i className="bi bi-chevron-right"></i><span className="current">{currentStep.text}</span></>}
                        </nav>
                        <div className="topbar-actions">
                            <a className="topbar-link" href="/swagger" target="_blank" rel="noreferrer">
                                <i className="bi bi-journal-code"></i> API Docs
                            </a>
                            <ThemeToggle />
                            <span className="version-chip">v1.0</span>
                        </div>
                    </header>
                    <main className="content">
                        {loadError && <div className="alert alert-danger">{loadError}</div>}
                        <Outlet />
                    </main>
                </div>
            </div>
        </ProjectContext.Provider>
    );
}
