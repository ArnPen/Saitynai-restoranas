import { useState } from "react";
import { api } from "../../api/api";
import { useConfirm } from "../../context/ConfirmContext";
import Img from "../Img/Img";
import EntityForm, { foodFields } from "../EntityForm/EntityForm";
import "./CategoryEditor.css";

export default function CategoryEditor({ category, onChanged, onError }) {
  const [editingFood, setEditingFood] = useState(null);
  const confirm = useConfirm();
  const [addingFood, setAddingFood] = useState(false);
  const [renaming, setRenaming] = useState(false);
  const [newName, setNewName] = useState(category.name);

  const run = async (action) => {
    try {
      await action();
      await onChanged();
    } catch (e) {
      onError(e.message);
    }
  };

  const rename = async (e) => {
    e.preventDefault();
    const name = newName.trim();
    setRenaming(false);
    if (name && name !== category.name)
      await run(() => api.updateCategory(category.restaurantId, category.id, { name }));
    else setNewName(category.name);
  };

  const removeCategory = async () => {
    if (
      await confirm({
        title: "Delete category",
        message: `Delete category "${category.name}" and all its dishes?`,
      })
    )
      run(() => api.deleteCategory(category.restaurantId, category.id));
  };

  const removeFood = async (food) => {
    if (
      await confirm({ title: "Delete dish", message: `Delete "${food.name}"?` })
    )
      run(() => api.deleteFood(category.restaurantId, category.id, food.id));
  };

  const saveFood = async (values, file, existing) => {
    const data = {
      name: values.name,
      description: values.description,
      price: Number(values.price),
    };
    const saved = existing
      ? await api.updateFood(category.restaurantId, category.id, existing.id, data)
      : await api.createFood(category.restaurantId, category.id, data);
    if (file) await api.uploadFoodImage(category.restaurantId, category.id, saved.id, file);
    setEditingFood(null);
    setAddingFood(false);
    await onChanged();
  };

  return (
    <section className="panel category-editor">
      <div className="row category-editor-head">
        {renaming ? (
          <form className="row category-editor-rename" onSubmit={rename}>
            <input
              aria-label="Category name"
              autoFocus
              required
              maxLength={100}
              value={newName}
              onChange={(e) => setNewName(e.target.value)}
            />
            <button className="btn btn-small">Save</button>
            <button
              type="button"
              className="btn btn-secondary btn-small"
              onClick={() => {
                setRenaming(false);
                setNewName(category.name);
              }}
            >
              Cancel
            </button>
          </form>
        ) : (
          <>
            <h3>{category.name}</h3>
            <button
              className="btn btn-secondary btn-small"
              onClick={() => setRenaming(true)}
            >
              Rename
            </button>
          </>
        )}
        <button className="btn btn-danger btn-small" onClick={removeCategory}>
          Delete category
        </button>
      </div>

      <ul className="category-editor-foods">
        {category.foods.map((food) => (
          <li key={food.id}>
            {editingFood === food.id ? (
              <EntityForm
                fields={foodFields}
                initial={food}
                submitLabel="Save dish"
                onSubmit={(v, f) => saveFood(v, f, food)}
                onCancel={() => setEditingFood(null)}
              />
            ) : (
              <div className="row category-editor-food">
                <Img
                  src={food.imageUrl}
                  alt={food.name}
                  className="category-editor-thumb"
                />
                <span className="category-editor-name">{food.name}</span>
                <span className="muted">{food.price.toFixed(2)} €</span>
                <button
                  className="btn btn-secondary btn-small"
                  onClick={() => setEditingFood(food.id)}
                >
                  Edit
                </button>
                <button
                  className="btn btn-danger btn-small"
                  onClick={() => removeFood(food)}
                >
                  Delete
                </button>
              </div>
            )}
          </li>
        ))}
      </ul>

      {addingFood ? (
        <EntityForm
          fields={foodFields}
          submitLabel="Add dish"
          onSubmit={(v, f) => saveFood(v, f, null)}
          onCancel={() => setAddingFood(false)}
        />
      ) : (
        <button className="btn btn-small" onClick={() => setAddingFood(true)}>
          + Add dish
        </button>
      )}
    </section>
  );
}
