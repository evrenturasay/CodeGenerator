import { http } from "./http";
import type { CreatePropertyDefinitionRequest, PropertyDefinitionDto, UpdatePropertyDefinitionRequest } from "../types/dto";

// PropertyDefinitionsController çağrıları.
export const propertiesApi = {
    getByEntity: (entityId: number) => http.get<PropertyDefinitionDto[]>(`/api/entities/${entityId}/properties`),
    create: (entityId: number, body: CreatePropertyDefinitionRequest) =>
        http.post<PropertyDefinitionDto>(`/api/entities/${entityId}/properties`, body),
    update: (id: number, body: UpdatePropertyDefinitionRequest) => http.put<PropertyDefinitionDto>(`/api/properties/${id}`, body),
    remove: (id: number) => http.del(`/api/properties/${id}`)
};
