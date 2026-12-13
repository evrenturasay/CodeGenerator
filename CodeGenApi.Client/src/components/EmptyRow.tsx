// Tablo boşken gösterilen satır.
export function EmptyRow({ colSpan, icon, text }: { colSpan: number; icon: string; text: string }) {
    return (
        <tr>
            <td colSpan={colSpan}>
                <div className="empty-state"><i className={`bi bi-${icon}`}></i><div>{text}</div></div>
            </td>
        </tr>
    );
}
