import React from 'react';
import classNames from 'classnames';

const Input = ({ id, name, type, placeholder, autoComplete, required, className, onChange, error }) => {
  const inputClasses = classNames(
    'appearance-none relative block w-full px-3 py-2 border border-gray-300 placeholder-gray-500 text-gray-900 rounded-md focus:outline-none focus:ring-indigo-500 focus:border-indigo-500 focus:z-10 sm:text-sm',
    className,
    { 'border-red-500': error }
  );

  return (
    <input
      id={id}
      name={name}
      type={type}
      placeholder={placeholder}
      autoComplete={autoComplete}
      required={required}
      onChange={onChange}
      className={inputClasses}
    />
  );
};

export default Input;