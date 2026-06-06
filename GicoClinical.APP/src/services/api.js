import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7244/api",
});

export const AutenticacaoAPI = {
  loginAsync: async (email, senha) => {
    const resposta = await api.post("/autenticacao/login", { email, senha });
    return resposta.data;
  },
};

export default api;