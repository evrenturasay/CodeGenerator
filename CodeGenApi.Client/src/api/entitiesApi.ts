import { http } from "./http";
import type { CreateEntityDefinitionRequest, EntityDefinitionDto, UpdateEntityDefinitionRequest } from "../types/dto";

// EntityDefinitionsController çağrıları.
export const entitiesApi = {
    getByProject: (projectId: number) => http.get<EntityDefinitionDto[]>(`/api/projects/${projectId}/entities`),
    create: (projectId: number, body: CreateEntityDefinitionRequest) =>
        http.post<EntityDefinitionDto>(`/api/projects/${projectId}/entities`, body),
    update: (id: number, body: UpdateEntityDefinitionRequest) => http.put<EntityDefinitionDto>(`/api/entities/${id}`, body),
    remove: (id: number) => http.del(`/api/entities/${id}`)
};
