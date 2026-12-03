import "./ObjectForm.css";
import {
  faArrowLeft,
  faCloudArrowUp,
  faFloppyDisk,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Link } from "react-router-dom";
import useForm from "../../hooks/useForm";
import FormControl from "../form/FormControl";
import SelectMenu from "../form/SelectMenu";
import FormTable from "./FormTable";
import SearchForm from "./SearchForm";

function ObjectForm({
  title,
  initialForm,
  validateForm,
  onSubmit,
  fields = [],
  selectFields = [],
  tableConfig = null,
  imageConfig = false,
  isEditPage,
  isReset = false,
  handleBusqueda,
}) {
  const basePath = "/" + location.pathname.split("/")[1];

  const {
    form,
    errors,
    handleChange,
    handleSelectChange,
    handleSubmit,
    setForm,
  } = useForm(initialForm, validateForm, onSubmit);

  const handleDeleteImage = (name) => {
    setForm((prevForm) => ({
      ...prevForm,
      [name]: null,
      imagePreview: null,
    }));
  };

  const handleTableAdd = (item) => {
    setForm((prev) => {
      return {
        ...prev,
        detalles: [
          ...prev.detalles,
          {
            elementoID: item.elementoID,
            nombre: item.nombre,
            valor: item.valor || null,
          },
        ],
      };
    });
  };

  const handleDelete = (id) => {
    let item = form.detalles.find((i) => i.elementoID === id);
    if (item && item.id) {
      tableConfig.setDeletedProducts((prev) => [...prev, item.id]);
    }
  };

  return (
    <div className="object-form">
      <div className="object-form-header">
        <Link to={basePath}>
          <FontAwesomeIcon icon={faArrowLeft} /> Regresar a la lista
        </Link>
        <h1>{title}</h1>
      </div>

      <div className="object-form-main">
        <div
          className="form-main-form"
          style={{ margin: tableConfig ? "auto" : "0 auto" }}
        >
          <form onSubmit={handleSubmit}>
            <div className="form-title">
              <h2>Información principal</h2>
            </div>
            <div className="controls">
              {fields.map((f, index) => (
                <div
                  key={index}
                  className={`form-row ${f.alone ? "alone" : ""}`}
                >
                  <FormControl
                    label={f.label}
                    iconName={f.iconName}
                    name={f.name}
                    type={f.type || "text"}
                    value={form[f.name]}
                    onChange={handleChange}
                    errorMessage={errors[f.name]}
                    min={f.min ?? 0}
                    placeholder={f.placeholder || ""}
                    step={f.step ?? 1}
                  />
                </div>
              ))}

              {selectFields.length > 0 && (
                <div className="form-row alone">
                  {selectFields.map((s, i) => (
                    <div key={i} className="form-row-select">
                      <span className="select-label">{s.label}</span>
                      <SelectMenu
                        onChange={(value) => handleSelectChange(s.name, value)}
                        options={s.options}
                        initialValue={s.initialValue}
                        isReset={isReset}
                      />
                      <span className="select-error">{errors[s.name]}</span>
                    </div>
                  ))}
                </div>
              )}
            </div>

            {tableConfig && (
              <>
                <SearchForm
                  options={tableConfig.options || []}
                  handleAdd={handleTableAdd}
                  usedOptions={form.detalles || []}
                  handleBusqueda={handleBusqueda}
                />
                <FormTable
                  headers={tableConfig.headers}
                  data={form.detalles || []}
                  setForm={setForm}
                  handleDelete={handleDelete}
                />
              </>
            )}

            <div
              className="form-save"
              style={{
                // order: isEditPage ? 1 : 2,
                marginBottom: isEditPage && "2rem",
              }}
            >
              <span>Cambios</span>
              <br />
              <button type="submit">
                <FontAwesomeIcon icon={faFloppyDisk} className="save-icon" />
                Guardar información
              </button>
            </div>
          </form>
        </div>

        {imageConfig && (
          <div className="form-main-img">
            <div className="img-container">
              <span>Imagen de {title}</span>
              <div className="image-preview">
                <img
                  src={form.imagePreview || "https://placehold.co/200"}
                  alt={`Imagen de ${title}`}
                />
              </div>
            </div>
            <div className="img-actions">
              <label className="image-add-btn">
                <input
                  type="file"
                  accept=".jpg,.jpeg,.png"
                  name="imagen"
                  onChange={handleChange}
                  hidden
                />
                <FontAwesomeIcon
                  icon={faCloudArrowUp}
                  className="upload-icon"
                />
                Cambiar imagen
              </label>
              <span className="valid-img-extension">
                JPG, JPEG, PNG. Tamaño máximo de 5MB.
              </span>
              {isEditPage && (
                <button
                  className="image-delete-btn"
                  onClick={() => handleDeleteImage("imagenUrl")}
                >
                  <span>Eliminar imagen</span>
                </button>
              )}
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default ObjectForm;
