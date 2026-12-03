import { useState } from "react";

function useForm(initialForm, validateForm, onSubmit) {
  const [form, setForm] = useState(initialForm);
  const [errors, setErrors] = useState({});

  const handleChange = (event) => {
    const { name, type, value, files } = event.target;

    if (type === "file") {
      const file = files[0];
      setForm({
        ...form,
        [name]: file,
        imagePreview: file ? URL.createObjectURL(file) : null,
      });

      if (errors[name]) {
        setErrors({
          ...errors,
          [name]: "",
        });
      }
      return;
    }

    setForm({
      ...form,
      [name]: value,
    });

    if (errors[name]) {
      setErrors({
        ...errors,
        [name]: "",
      });
    }
  };

  const handleSelectChange = (name, value) => {
    setForm({
      ...form,
      [name]: value,
    });

    if (errors[name]) {
      setErrors({
        ...errors,
        [name]: "",
      });
    }
  };

  const handleSubmit = (event) => {
    event.preventDefault();
    const validationErrors = validateForm(form);
    setErrors(validationErrors);

    if (Object.keys(validationErrors).length === 0) {
      onSubmit(form);
    }
  };

  return {
    form,
    errors,
    handleChange,
    handleSelectChange,
    handleSubmit,
    setForm,
  };
}

export default useForm;
