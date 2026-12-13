// Tüm API servislerinin kullandığı ortak fetch sarmalayıcısı.

async function readError(response: Response): Promise<string> {
    try {
        // ProblemDetails / ValidationProblemDetails yanıtından okunabilir mesaj çıkarır.
        const problem = await response.json();
        if (problem.errors) {
            return Object.values(problem.errors as Record<string, string[]>).flat().join(" ");
        }
        return problem.detail || problem.title || response.statusText;
    } catch {
        return response.statusText || "Request failed.";
    }
}

async function request<T>(method: string, url: string, body?: unknown): Promise<T> {
    const options: RequestInit = { method, headers: {} };
    if (body !== undefined) {
        options.headers = { "Content-Type": "application/json" };
        options.body = JSON.stringify(body);
    }

    const response = await fetch(url, options);
    if (!response.ok) {
        throw new Error(await readError(response));
    }
    if (response.status === 204) {
        return undefined as T;
    }
    return response.json() as Promise<T>;
}

export const http = {
    get: <T>(url: string) => request<T>("GET", url),
    post: <T>(url: string, body: unknown) => request<T>("POST", url, body),
    put: <T>(url: string, body: unknown) => request<T>("PUT", url, body),
    del: (url: string) => request<void>("DELETE", url)
};

export function errorMessage(error: unknown): string {
    return error instanceof Error ? error.message : String(error);
}
