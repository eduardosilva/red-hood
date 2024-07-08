import React from 'react';
import classNames from 'classnames';

const Button = ({ type, className, children, onClick}) => {
  const buttonClasses = classNames(
    'group relative w-full flex justify-center py-2 px-4 border border-transparent text-sm font-medium rounded-md text-white focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500',
    className
  );

  return (
    <button
      type={type}
      className={buttonClasses}
      onClick={onClick}
    >
      {children}
    </button>
  );
};

export default Button;