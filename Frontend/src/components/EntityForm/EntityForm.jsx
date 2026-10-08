import { useState } from "react";
import "./EntityForm.css";

/**
 * Shared form for restaurants and foods.
 * `fields` lists the extra inputs to render; every entity also supports an optional image upload.
 */
export default function EntityForm({
  fields,
  initial = {},
  submitLabel,
  onSubmit,
  onCancel,
  resetOnSubmit = false,
}) {
  const [values, setValues] = useState(() =>
    Object.fromEntries(fields.map((f) => [f.name, initial[f.name] ?? ""])),
  );
  const [file, setFile] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const submit = async (e) => {
    e.preventDefault();
    const form = e.currentTarget;
    setBusy(true);
    setError("");
    try {
      await onSubmit(values, file);
      if (resetOnSubmit) {
        setValues(Object.fromEntries(fields.map((f) => [f.name, ""])));
        setFile(null);
        form.reset();
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <form className="entity-form" onSubmit={submit}>
      {error && <div className="alert">{error}</div>}
      {fields.map((f) => (
        <div className="field" key={f.name}>
          <label>{f.label}</label>
          {f.type === "textarea" ? (
            <textarea
              rows={3}
              maxLength={f.maxLength}
              value={values[f.name]}
              required={f.required}
              onChange={(e) =>
                setValues({ ...values, [f.name]: e.target.value })
              }
            />
          ) : (
            <input
              type={f.type ?? "text"}
              step={f.step}
              min={f.min}
              maxLength={f.maxLength}
              value={values[f.name]}
              required={f.required}
              onChange={(e) =>
                setValues({ ...values, [f.name]: e.target.value })
              }
            />
          )}
        </div>
      ))}
      <div className="field">
        <label>Image</label>
        <input
          type="file"
          accept="image/png,image/jpeg,image/webp,image/gif"
          onChange={(e) => setFile(e.target.files[0] ?? null)}
        />
      </div>
      <div className="row">
        <button className="btn" disabled={busy}>
          {submitLabel}
        </button>
        {onCancel && (
          <button
            type="button"
            className="btn btn-secondary"
            onClick={onCancel}
          >
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}

export const restaurantFields = [
  { name: "name", label: "Name", required: true, maxLength: 100 },
  {
    name: "description",
    label: "Description",
    type: "textarea",
    maxLength: 2000,
  },
  { name: "address", label: "Address", maxLength: 200 },
];

export const foodFields = [
  { name: "name", label: "Name", required: true, maxLength: 100 },
  {
    name: "description",
    label: "Description",
    type: "textarea",
    maxLength: 2000,
  },
  {
    name: "price",
    label: "Price (€)",
    type: "number",
    step: "0.01",
    min: 0,
    required: true,
  },
];
