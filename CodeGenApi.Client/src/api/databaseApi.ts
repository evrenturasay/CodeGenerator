import { http } from "./http";
import type { DatabaseConnectionRequest, DatabaseOperationResult } from "../types/dto";

// DatabaseIntegrationController çağrıları.
export const databaseApi = {
    test: (body: DatabaseConnectionRequest) => http.post<DatabaseOperationResult>("/api/database/test", body),
    apply: (projectId: number, body: DatabaseConnectionRequest) =>
        http.post<DatabaseOperationResult>(`/api/projects/${projectId}/database/apply`, body)
};
