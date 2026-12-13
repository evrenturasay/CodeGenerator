import { createContext, useCallback, useContext, useRef, useState, type ReactNode } from "react";
import { Button, Modal, Toast, ToastContainer } from "react-bootstrap";

// Uygulama genelinde kısa bildirim (toast) ve silme onayı penceresi sağlar.

interface FeedbackApi {
    toast: (message: string) => void;
    confirm: (title: string, message: string, confirmText?: string) => Promise<boolean>;
}

interface ToastItem {
    id: number;
    message: string;
}

interface ConfirmState {
    title: string;
    message: string;
    confirmText: string;
}

const FeedbackContext = createContext<FeedbackApi | null>(null);

export function FeedbackProvider({ children }: { children: ReactNode }) {
    const [toasts, setToasts] = useState<ToastItem[]>([]);
    const [confirmState, setConfirmState] = useState<ConfirmState | null>(null);
    const resolver = useRef<((value: boolean) => void) | null>(null);
    const nextId = useRef(1);

    const toast = useCallback((message: string) => {
        const id = nextId.current++;
        setToasts(list => [...list, { id, message }]);
    }, []);

    const confirm = useCallback((title: string, message: string, confirmText = "Delete") => {
        setConfirmState({ title, message, confirmText });
        return new Promise<boolean>(resolve => { resolver.current = resolve; });
    }, []);

    function closeConfirm(result: boolean) {
        resolver.current?.(result);
        resolver.current = null;
        setConfirmState(null);
    }

    return (
        <FeedbackContext.Provider value={{ toast, confirm }}>
            {children}

            <ToastContainer position="bottom-end" className="p-3 position-fixed">
                {toasts.map(t => (
                    <Toast key={t.id} className="app-toast border-0" autohide delay={2500}
                           onClose={() => setToasts(list => list.filter(x => x.id !== t.id))}>
                        <div className="d-flex">
                            <Toast.Body><i className="bi bi-check-circle-fill me-2"></i>{t.message}</Toast.Body>
                            <button type="button" className="btn-close me-2 m-auto" aria-label="Close"
                                    onClick={() => setToasts(list => list.filter(x => x.id !== t.id))}></button>
                        </div>
                    </Toast>
                ))}
            </ToastContainer>

            <Modal show={confirmState !== null} onHide={() => closeConfirm(false)} centered>
                <Modal.Body className="p-4">
                    <div className="d-flex gap-3">
                        <div className="confirm-icon"><i className="bi bi-trash3"></i></div>
                        <div>
                            <h5 className="mb-1">{confirmState?.title}</h5>
                            <p className="text-muted mb-0">{confirmState?.message}</p>
                        </div>
                    </div>
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="light" onClick={() => closeConfirm(false)}>Cancel</Button>
                    <Button variant="danger" onClick={() => closeConfirm(true)}>{confirmState?.confirmText}</Button>
                </Modal.Footer>
            </Modal>
        </FeedbackContext.Provider>
    );
}

export function useFeedback(): FeedbackApi {
    const context = useContext(FeedbackContext);
    if (!context) throw new Error("useFeedback must be used inside FeedbackProvider.");
    return context;
}
