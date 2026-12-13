import { Navigate, Route, Routes } from "react-router";
import { Layout } from "./components/Layout";
import { ProjectsPage } from "./pages/ProjectsPage";
import { EntitiesPage } from "./pages/EntitiesPage";
import { FieldsPage } from "./pages/FieldsPage";
import { RelationsPage } from "./pages/RelationsPage";
import { CodePage } from "./pages/CodePage";
import { DatabasePage } from "./pages/DatabasePage";

// Sayfa yönlendirmeleri. Proje sayfaları /projects/{projectId}/{adım} adresindedir.
export function App() {
    return (
        <Routes>
            <Route element={<Layout />}>
                <Route index element={<ProjectsPage />} />
                <Route path="projects/:projectId">
                    <Route index element={<Navigate to="entities" replace />} />
                    <Route path="entities" element={<EntitiesPage />} />
                    <Route path="fields" element={<FieldsPage />} />
                    <Route path="relations" element={<RelationsPage />} />
                    <Route path="code" element={<CodePage />} />
                    <Route path="database" element={<DatabasePage />} />
                </Route>
                <Route path="*" element={<Navigate to="/" replace />} />
            </Route>
        </Routes>
    );
}
