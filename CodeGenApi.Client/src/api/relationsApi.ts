import { http } from "./http";
import type { CreateRelationDefinitionRequest, RelationDefinitionDto } from "../types/dto";

// RelationDefinitionsController çağrıları.
export const relationsApi = {
    getByProject: (projectId: number) => http.get<RelationDefinitionDto[]>(`/api/projects/${projectId}/relations`),
    create: (projectId: number, body: CreateRelationDefinitionRequest) =>
        http.post<RelationDefinitionDto>(`/api/projects/${projectId}/relations`, body),
    remove: (id: number) => http.del(`/api/relations/${id}`)
};
