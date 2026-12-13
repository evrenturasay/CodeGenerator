import { createContext, useContext } from "react";
import type { ProjectDto } from "../types/dto";

// Seçili proje: Layout adresteki projectId'ye göre yükler, proje sayfaları buradan okur.
export interface ProjectContextValue {
    projectId: number | null;
    project: ProjectDto | null;
}

export const ProjectContext = createContext<ProjectContextValue>({ projectId: null, project: null });

export function useProject(): ProjectContextValue & { projectId: number } {
    const value = useContext(ProjectContext);
    if (value.projectId === null) throw new Error("useProject must be used on a project page.");
    return value as ProjectContextValue & { projectId: number };
}
