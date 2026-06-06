import { useState } from "react";
import style from "./Topbar.module.css";
import { MdMenu, MdClose } from "react-icons/md";

export function Topbar({ children, onToggleSidebar, sidebarAberta }) {
  const usuarioLogado = JSON.parse(localStorage.getItem("usuarioLogado")) || {};
  const nome = usuarioLogado.nome || "Usuário";

  return (
    <div>
      <div className={style.topbar}>
        <button
          className={style.botaoMenu}
          onClick={onToggleSidebar}
        >
          {sidebarAberta ? <MdClose /> : <MdMenu />}
        </button>

        <span className={style.titulo}>GiCo Clinical System</span>

        <div className={style.usuario}>
          <span>{nome}</span>
        </div>
      </div>

      <div className={style.conteudo}>
        {children}
      </div>
    </div>
  );
}