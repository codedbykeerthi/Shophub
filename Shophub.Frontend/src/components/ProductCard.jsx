import React from "react";
import bag from "../assets/bag1.jpg";

const ProductCard = () => {
  return (
    <section className="w-64 bg-white mx-auto rounded-lg shadow-lg overflow-hidden">
      <div className="relative h-64 w-full">
        {/* Image */}
        <img className="object-contain h-full p-4" src={bag} alt="Bag" />

        {/* SALE Badge */}
        <div className="absolute top-2 right-2 text-white bg-red-500 py-1 px-2 rounded-md text-sm font-medium ">
          SALE
        </div>
      </div>

      {/* Content */}
      <div className="w-full space-y-3 px-2 py-3">
        <h1 className="text-sm font-medium leading-tight">
          Women's Ushawu Satchel Bag | Satchel Handbag for Work
        </h1>
        <h2 className="text-lg font-semibold">₹ 1500</h2>
      </div>

      <div className="px-4 pb-4">
        <button className="w-full py-2 px-4 rounded-lg text-white bg-blue-500 hover:bg-blue-600 transition">
          Add to cart
        </button>
      </div>
    </section>
  );
};

export default ProductCard;
