import { createContext, useCallback, useContext, useState } from "react";
import { AlertTriangle } from "lucide-react";
import Modal from "../components/Modal/Modal";

const ConfirmContext = createContext(null);

export function ConfirmProvider({ children }) {
  const [state, setState] = useState(null);

  const confirm = useCallback(
    (options) => new Promise((resolve) => setState({ ...options, resolve })),
    [],
  );

  const close = (result) => {
    state.resolve(result);
    setState(null);
  };

  return (
    <ConfirmContext.Provider value={confirm}>
      {children}
      {state && (
        <Modal
          title={state.title ?? "Are you sure?"}
          onClose={() => close(false)}
          footer={
            <>
              <button
                className="btn btn-secondary"
                onClick={() => close(false)}
              >
                Cancel
              </button>
              <button className="btn btn-danger" onClick={() => close(true)}>
                {state.confirmLabel ?? "Delete"}
              </button>
            </>
          }
        >
          <div className="row">
            <AlertTriangle size={28} color="var(--danger)" aria-hidden="true" />
            <p>{state.message}</p>
          </div>
        </Modal>
      )}
    </ConfirmContext.Provider>
  );
}

export const useConfirm = () => useContext(ConfirmContext);
