import { http } from "./http";
import type { GeneratedFile } from "../types/dto";

// CodeGenerationController çağrıları.
export const codeApi = {
    generate: (projectId: number) => http.get<GeneratedFile[]>(`/api/projects/${projectId}/code`),
    zipUrl: (projectId: number) => `/api/projects/${projectId}/code/zip`
};
