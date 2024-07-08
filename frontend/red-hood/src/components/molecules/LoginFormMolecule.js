import React, { useState } from 'react';
import FormInputFieldMolecule from './FormInputFieldMolecule';
import Button from '../atoms/Button';

const LoginFormMolecule = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [errors, setErrors] = useState({});

  console.log(process.env)

  const handleClick = async () => {

    // Validation
    const errors = {};
    if (!email) {
      errors.email = 'Email is required';
    }
    if (!password) {
      errors.password = 'Password is required';
    }

    if (Object.keys(errors).length > 0) {
      setErrors(errors);
      return;
    }

    try {
      const response = await fetch(`http://localhost:3000/api/auth/login`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, password }),
      });

      if (response.ok) {
        // const data = await response.json();
        // onLogin(data); // Handle successful login
      } else {
        console.error('Authentication failed');
      }
    } catch (error) {
      console.error('Error authenticating:', error);
    }

  };

  return (
    <form className="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-md w-full space-y-8 bg-white p-8 border border-gray-200 rounded-lg">
        <div>
          <h2 className="mt-6 text-2xl font-extrabold text-gray-900">Sign in to platform</h2>
        </div>
        <div className="space-y-6">
          <FormInputFieldMolecule
            id="email-address"
            label="Email address"
            type="email"
            autoComplete="email"
            required
            placeholder="Email address"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            error={errors.email} 
          />
          <FormInputFieldMolecule
            id="password"
            label="Password"
            type="password"
            autoComplete="current-password"
            required
            placeholder="Password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            error={errors.password} // Pass error message for password field
          />
        </div>
        <Button
          type="button"
          className="bg-indigo-600 hover:bg-indigo-700"
          onClick={handleClick}
        >
          Sign in
        </Button>
      </div>
    </form>
  );
};

export default LoginFormMolecule;