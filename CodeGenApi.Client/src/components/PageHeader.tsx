import type { ReactNode } from "react";

// Her sayfanın üstündeki marka bandı: ikon, adım etiketi, başlık, açıklama ve sağda butonlar.
interface PageHeaderProps {
    icon: string;
    eyebrow: string;
    title: string;
    description: ReactNode;
    actions?: ReactNode;
    large?: boolean;
    children?: ReactNode;
}

export function PageHeader({ icon, eyebrow, title, description, actions, large, children }: PageHeaderProps) {
    return (
        <div className={`page-header${large ? " hero-lg" : ""}`}>
            <div className="hero-text">
                <span className="hero-icon"><i className={`bi bi-${icon}`}></i></span>
                <div className="eyebrow">{eyebrow}</div>
                <h1>{title}</h1>
                <p>{description}</p>
                {children}
            </div>
            {actions && <div className="d-flex gap-2">{actions}</div>}
        </div>
    );
}
