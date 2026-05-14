const API_URL = "http://localhost:5086/api";

export const registerUser = async (userData) => {
  console.log(JSON.stringify(userData));

  const response = await fetch(`${API_URL}/Auth/register`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(userData),
  });

  if (!response.ok) {
    const errorData = await response.text();
    throw new Error(errorData || "Registration failed");
  }

  return response.json();
};

export const loginUser = async (userData) => {
  console.log(JSON.stringify(userData));

  const response = await fetch(`${API_URL}/Auth/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(userData),
  });

  if (!response.ok) {
    const errorData = await response.text();
    throw new Error(errorData || "Login Failed");
  }

  return response.json(); 
};
