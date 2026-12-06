import { useEffect, useState } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { api } from '../services/api';

export default function RequireAuth() {
    const location = useLocation();
    const [ok, setOk] = useState<boolean | null>(null);

    useEffect(() => {
        let cancelled = false;
        api.get('/auth/me', { headers: { 'X-Skip-Auth-Redirect': '1' } })
            .then(() => { if (!cancelled) setOk(true); })
            .catch(() => { if (!cancelled) setOk(false); });
        return () => { cancelled = true; };
    }, []);

    if (ok === null) {
        return <div className="p-4 text-muted small">確認登入狀態…</div>;
    }

    if (!ok) {
        return <Navigate to="/login" state={{ from: location }} replace />;
    }

    return <Outlet />;
}
