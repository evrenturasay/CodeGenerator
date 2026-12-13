// CodeGenApi.Common/Dto içindeki C# record'larının TypeScript karşılıkları.
// API JSON'u camelCase döndürdüğü için alan adları camelCase'tir.

export type PropertyDataType = "String" | "Int" | "Long" | "Decimal" | "Bool" | "DateTime" | "Guid";

export const propertyDataTypes: PropertyDataType[] = ["String", "Int", "Long", "Decimal", "Bool", "DateTime", "Guid"];

export interface ProjectDto {
    id: number;
    name: string;
    description: string | null;
    createdAt: string;
    entityCount: number;
    databaseName: string;
    propertyCount: number;
    relationCount: number;
    // Hiç alanı olmayan varlık sayısı (hazırlık kontrolü için).
    emptyEntityCount: number;
}

export interface CreateProjectRequest {
    name: string;
    description: string | null;
}

export type UpdateProjectRequest = CreateProjectRequest;

export interface EntityDefinitionDto {
    id: number;
    projectId: number;
    name: string;
    propertyCount: number;
}

export interface CreateEntityDefinitionRequest {
    name: string;
}

export type UpdateEntityDefinitionRequest = CreateEntityDefinitionRequest;

export interface PropertyDefinitionDto {
    id: number;
    entityDefinitionId: number;
    name: string;
    dataType: PropertyDataType;
    isRequired: boolean;
    maxLength: number | null;
    isUnique: boolean;
}

export interface CreatePropertyDefinitionRequest {
    name: string;
    dataType: PropertyDataType;
    isRequired: boolean;
    maxLength: number | null;
    isUnique: boolean;
}

export type UpdatePropertyDefinitionRequest = CreatePropertyDefinitionRequest;

export type RelationType = "OneToMany" | "OneToOne" | "ManyToMany";

export interface RelationDefinitionDto {
    id: number;
    projectId: number;
    relationType: RelationType;
    principalEntityId: number;
    principalEntityName: string;
    dependentEntityId: number;
    dependentEntityName: string;
    // 1-N ve 1-1'de dolu; N-N'de null.
    foreignKeyName: string | null;
    // Yalnızca N-N'de dolu.
    joinTableName: string | null;
}

export interface CreateRelationDefinitionRequest {
    principalEntityId: number;
    dependentEntityId: number;
    relationType: RelationType;
}

export interface GeneratedFile {
    path: string;
    content: string;
}

export interface DatabaseConnectionRequest {
    host: string;
    port: number;
    database: string;
    username: string;
    password: string;
}

export interface DatabaseOperationResult {
    success: boolean;
    message: string;
    tables: string[];
}
