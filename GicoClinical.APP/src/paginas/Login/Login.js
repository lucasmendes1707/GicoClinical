import style from "./Login.module.css";
import Logo from "../../assets/GicoClinical.png";
import Form from "react-bootstrap/Form";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { AutenticacaoAPI } from "../../services/api";

export function Login() {
  const [email, setEmail] = useState("");
  const [senha, setSenha] = useState("");
  const [carregando, setCarregando] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!email || !senha) {
      alert("Preencha todos os campos");
      return;
    }

    try {
      setCarregando(true);
      const resposta = await AutenticacaoAPI.loginAsync(email, senha);

      if (resposta) {
        const usuarioLogado = {
          usuarioId: resposta.usuarioId,
          nome: resposta.nome,
          email: resposta.email,
          perfil: resposta.perfil,
          tecnicoId: resposta.tecnicoId,
        };

        localStorage.setItem("usuarioLogado", JSON.stringify(usuarioLogado));

        if (resposta.perfil === "EnfermeiroChefe") {
          navigate("/chefe/home");
        } else {
          navigate("/tecnico/home");
        }
      }
    } catch (error) {
      console.error("Erro no login:", error);
      alert("Email ou senha inválidos.");
    } finally {
      setCarregando(false);
    }
  };

  return (
    <div className={style.container}>
      <div className={style.ladoEsquerdo}>
        <div className={style.overlay}>
          <div className={style.textoImagem}>
            <h1>Cuidando de quem cuida</h1>
            <p>
              Sistema inteligente de gestão de equipes de enfermagem
            </p>
          </div>
        </div>
      </div>

      <div className={style.ladoDireito}>
        <div className={style.formContainer}>
          <img src={Logo} alt="GiCo Clinical System" className={style.logo} />

          <h2 className={style.titulo}>Bem-vindo</h2>
          <p className={style.subtitulo}>Faça login para continuar</p>

          <Form onSubmit={handleSubmit}>
            <Form.Group className="mb-3">
              <Form.Label className={style.label}>Email</Form.Label>
              <Form.Control
                type="email"
                placeholder="seu@email.com"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className={style.input}
                required
              />
            </Form.Group>

            <Form.Group className="mb-4">
              <Form.Label className={style.label}>Senha</Form.Label>
              <Form.Control
                type="password"
                placeholder="••••••••"
                value={senha}
                onChange={(e) => setSenha(e.target.value)}
                className={style.input}
                required
              />
            </Form.Group>

            <button
              type="submit"
              className={style.botao}
              disabled={carregando}
            >
              {carregando ? "Entrando..." : "Entrar"}
            </button>
          </Form>
        </div>
      </div>
    </div>
  );
}