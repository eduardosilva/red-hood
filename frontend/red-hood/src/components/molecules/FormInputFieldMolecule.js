import React from 'react';
import Input from '../atoms/Input'

const FormInputFieldMolecule = ({ id, label, type, autoComplete, required, placeholder, value, onChange, error }) => {
    return (
      <div className="relative">
        <label htmlFor={id} className="sr-only">{label}</label>
        <Input
          id={id}
          type={type}
          autoComplete={autoComplete}
          required={required}
          value={value}
          onChange={onChange}
          className="rounded-none"
          placeholder={placeholder}
          error={error} 
        />
        {error && <p className="absolute inset-y-0 right-0 flex items-center pr-3 text-sm text-red-500">{error}</p>}
      </div>
    );
  };
  
  export default FormInputFieldMolecule;