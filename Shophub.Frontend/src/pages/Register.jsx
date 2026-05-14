import React, { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { registerUser } from "../services/authService";

const Register = () => {
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleRegister = async (e) => {
    e.preventDefault();
    setError("");

    if (!email || !firstName || !password) {
      setError("Please fill all required fields");
      console.log("Please fill all required fields");
      return;
    }

    try {
      setLoading(true);
      const data = await registerUser({ firstName, lastName, email, password });

      console.log("Registered:", data);

      //localStorage.setItem("accessToken", data.token);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="w-full max-w-lg p-6 mt-10 mx-auto rounded-lg border border-slate-300">
      {/* Error handling */}
      {error && <p className="text-red-500 text-center">{error}</p>}
      
      <div className="mb-6 text-center">
        <h2 className="text-xl font-semibold mb-2">Register</h2>
        <p className="text-sm text-slate-600">Create an account to continue</p>
      </div>

      <form className="space-y-4 mx-3" action="" onSubmit={handleRegister}>
        <div className="w-full flex justify-between flex-wrap">
          <div className="w-1/2 mb-2">
            <label className="block text-start text-sm mb-1" htmlFor="fname">
              First Name
            </label>
            <input
              className="border border-slate-300 rounded-md py-2 px-3"
              type="text"
              id="fname"
              placeholder="First name"
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
            />
          </div>

          <div className="w-1/2 mb-2">
            <label className="block text-start text-sm mb-1" htmlFor="lname">
              Last name
            </label>
            <input
              className="border border-slate-300 rounded-md py-2  px-3"
              type="text"
              id="lname"
              placeholder="Last name"
              onChange={(e) => setLastName(e.target.value)}
            />
          </div>
        </div>

        <div className="w-full mb-5">
          <label className="block text-start text-sm mb-1" htmlFor="email">
            Email
          </label>
          <input
            className="w-full border border-slate-300 rounded-md py-2 px-3"
            type="email"
            id="email"
            placeholder="example@mail.com"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>

        <div className="w-full mb-5">
          <label className="block text-start text-sm mb-1" htmlFor="pwd">
            Password
          </label>
          <input
            className="w-full border border-slate-300 rounded-md py-2 px-3"
            type="password"
            name="Password"
            id="pwd"
            placeholder="•••••••••"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>

        <button
          className="w-full py-2 my-6 rounded-lg text-white bg-blue-500"
          type="submit"
          disabled={loading}>
          Sign up
        </button>

        <p className="text-sm text-center">
          Already have an account?
          <Link className="text-blue-500 font-semibold" to="/login">
            Sign In
          </Link>
        </p>
      </form>
    </div>
  );
};

export default Register;
