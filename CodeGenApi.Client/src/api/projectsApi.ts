import { http } from "./http";
import type { CreateProjectRequest, ProjectDto, UpdateProjectRequest } from "../types/dto";

// ProjectsController (api/projects) çağrıları.
export const projectsApi = {
    getAll: () => http.get<ProjectDto[]>("/api/projects"),
    getById: (id: number) => http.get<ProjectDto>(`/api/projects/${id}`),
    create: (body: CreateProjectRequest) => http.post<ProjectDto>("/api/projects", body),
    update: (id: number, body: UpdateProjectRequest) => http.put<ProjectDto>(`/api/projects/${id}`, body),
    remove: (id: number) => http.del(`/api/projects/${id}`)
};
