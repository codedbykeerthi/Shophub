import React, { useState } from "react";
import { Link } from "react-router-dom";
import { loginUser } from "../services/authService";
const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleLogin = async (e) => {
    e.preventDefault();
    setError("");

    if (!email || !password) {
      setError("Please enter Email and password");
      return;
    }

    try {
      setLoading(true);
      const data = await loginUser({ email, password });

      console.log("Logged In:", data.message);
    } catch (err) {
      console.log(err);
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="w-full max-w-sm p-6 mx-auto mt-10 rounded-lg border border-slate-200">
      
      {error && <p className="text-red-500 text-center">{error}</p>}
      <div className="mb-6 text-center">
        <h2 className="text-xl font-semibold mb-2">Login</h2>
        <p className="text-sm text-slate-600">Please enter your credentials</p>
      </div>

      <div>
        <form className="space-y-4 mx-3" action="" onSubmit={handleLogin}>
          <div className="w-full mb-5">
            <label className="block text-sm mb-1 text-start" htmlFor="email">
              Email
            </label>
            <input
              className="w-full px-3 border rounded-md py-2 border-slate-200"
              type="email"
              id="email"
              placeholder="email@mail.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          <div className="w-full mb-5">
            <label className="block text-sm mb-1 text-start" htmlFor="pwd">
              Password
            </label>
            <input
              className="w-full px-3 border rounded-md py-2 border-slate-200"
              type="password"
              id="pwd"
              placeholder="•••••••••"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>

          <button
            className="w-full p-2 text-white mb-4 font-semibold rounded-lg bg-blue-500"
            type="submit"
            disabled={loading}
          >
            Login
          </button>

          <p className="text-sm text-center">
            Don't have an account?
            <Link className="text-blue-500 font-semibold" to="/register">
              Sign up
            </Link>
          </p>
        </form>
      </div>
    </div>
  );
};

export default Login;
