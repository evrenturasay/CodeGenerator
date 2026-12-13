import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter } from "react-router";
import "bootstrap/dist/css/bootstrap.min.css";
import "bootstrap-icons/font/bootstrap-icons.min.css";
import "highlight.js/styles/github-dark.min.css";
import "./styles/app.css";
import { App } from "./App";
import { FeedbackProvider } from "./context/FeedbackContext";

createRoot(document.getElementById("root")!).render(
    <StrictMode>
        <BrowserRouter>
            <FeedbackProvider>
                <App />
            </FeedbackProvider>
        </BrowserRouter>
    </StrictMode>
);
