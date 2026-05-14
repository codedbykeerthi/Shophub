import React from "react";
import { Link } from "react-router-dom";

const Navbar = () => {
  return (
    <div className='fixed w-full'>
      <nav className="bg-indigo-50">
        <div className="flex flex-wrap justify-between items-center mx-auto max-w-screen-xl p-4">
          <div className="space-x-3">
            <span className="self-center text-xl font-bold">
              Shophub
            </span>
          </div>

          <div className="flex font-medium text-xs items-center space-x-6">
            <Link className="hover:underline hover:text-red-400" to="/register">Sign in</Link>
            <Link className="hover:underline hover:text-green-600">Cart</Link>
          </div>
        </div>
      </nav>

      <nav className="border-y border-slate-300">
        <div className="flex  items-center font-medium text-xs flex-wrap space-x-6 p-3">
          <Link>All</Link>
          <Link to="/">Home</Link>
          <Link>Hot offers</Link>
          <Link>Gift boxes</Link>
          <Link>Gift boxes</Link>
        </div>
      </nav>
    </div>
  );
};

export default Navbar;
