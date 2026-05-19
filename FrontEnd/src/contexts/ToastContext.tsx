import React, { createContext, useContext, useState, useCallback } from 'react';

type ToastType = 'info' | 'success' | 'error';
interface ToastItem { id: string; type: ToastType; message: string }

interface ToastContextValue { addToast: (t: { type?: ToastType; message: string }) => void }

const ToastContext = createContext<ToastContextValue | undefined>(undefined);

export const useToast = () => {
  const ctx = useContext(ToastContext);
  if (!ctx) throw new Error('useToast must be used within ToastProvider');
  return ctx;
};

export const ToastProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [toasts, setToasts] = useState<ToastItem[]>([]);

  const remove = useCallback((id: string) => {
    setToasts((t) => t.filter(x => x.id !== id));
  }, []);

  const addToast = useCallback(({ type = 'info', message }: { type?: ToastType; message: string }) => {
    const id = String(Date.now()) + Math.random().toString(36).slice(2, 8);
    const item: ToastItem = { id, type, message };
    setToasts((t) => [...t, item]);
    setTimeout(() => remove(id), 5000);
  }, [remove]);

  return (
    <ToastContext.Provider value={{ addToast }}>
      {children}
      <div className="toast-container">
        {toasts.map((t) => (
          <div key={t.id} className={`toast toast-${t.type}`} onClick={() => remove(t.id)}>
            {t.message}
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  );
};
