import { useState } from "react";

// Sayfada kalıcı gösterilen hata / uyarı kutusu.
export interface AlertMessage {
    type: "danger" | "warning";
    message: string;
}

export function useAlert() {
    const [alert, setAlert] = useState<AlertMessage | null>(null);
    return {
        alert,
        showError: (message: string) => setAlert({ type: "danger", message }),
        showWarning: (message: string) => setAlert({ type: "warning", message }),
        clearAlert: () => setAlert(null)
    };
}

export function AlertBox({ alert, onClose }: { alert: AlertMessage | null; onClose: () => void }) {
    if (!alert) return null;
    const icon = alert.type === "warning" ? "exclamation-triangle" : "x-circle";
    return (
        <div className={`alert alert-${alert.type} alert-dismissible d-flex align-items-start gap-2`}>
            <i className={`bi bi-${icon} mt-1`}></i>
            <div>{alert.message}</div>
            <button type="button" className="btn-close" aria-label="Close" onClick={onClose}></button>
        </div>
    );
}
