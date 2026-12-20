# Estudo: back-end com banco de dados para a Estante de Livros

## 1. O problema

A primeira versão da `Estante de Livros.html` guarda os livros no **`localStorage`**, um espaço de armazenamento dentro do navegador. Isso tem três limitações:

| Limitação | Por quê |
|---|---|
| Cada pessoa só vê os próprios livros | Os dados ficam no computador de quem postou, não num lugar central |
| Os livros somem ao limpar o navegador | O `localStorage` é apagado junto com o histórico ou os dados do site |
| Não dá para saber quem postou o quê | Não há usuários, então não dá para impedir alguém de apagar o livro de outra pessoa |

Para resolver isso é preciso um **back-end**: um computador que fica ligado na internet, guarda os dados num **banco de dados** e decide quem pode fazer o quê.

```
ANTES (só front-end)                 DEPOIS (front-end + back-end)

 Navegador da Ana                     Navegador da Ana ─┐
 └─ localStorage (só dela)                              ├──► Servidor ──► Banco de dados
                                      Navegador do Bruno┘    (regras)     (livros de todos)
 Navegador do Bruno
 └─ localStorage (só dele)
```

## 2. Conceitos importantes

- **Front-end**: o que roda no navegador (HTML, CSS, JavaScript). Qualquer pessoa pode ver e alterar esse código, então **nunca se pode confiar só no front-end** para segurança.
- **Back-end**: o que roda no servidor. É ele quem guarda os dados e aplica as regras.
- **Banco de dados**: onde os dados ficam organizados. Pode ser **relacional/SQL** (tabelas com colunas, como uma planilha com regras, ex.: PostgreSQL) ou **NoSQL** (documentos em formato parecido com JSON, ex.: Firestore).
- **API**: o "cardápio" de pedidos que o front-end pode fazer ao back-end (listar livros, criar livro, apagar livro...).
- **BaaS (Backend as a Service)**: um serviço que já entrega banco de dados, API, login e hospedagem prontos. Você não precisa programar nem manter um servidor. Firebase e Supabase são os exemplos mais conhecidos.
- **Autenticação**: descobrir **quem** é o usuário (login).
- **Autorização**: decidir **o que** esse usuário pode fazer (ex.: só o dono apaga o próprio livro).

## 3. As opções

### Opção A: Firebase (Google)
- Banco **NoSQL** (Firestore), login, hospedagem, tempo real.
- **Prós:** muito popular, muitos tutoriais, tempo real excelente, funciona direto do HTML.
- **Contras:** NoSQL exige pensar diferente para consultas com relações (ex.: contar curtidas); as regras de segurança usam uma linguagem própria do Firebase; você fica mais preso à plataforma do Google.

### Opção B: Supabase ✅ (escolhida)
- Banco **PostgreSQL** (SQL de verdade), API gerada automaticamente, login, tempo real e armazenamento de arquivos.
- **Prós:** você aprende **SQL**, que serve para a carreira toda; segurança com **RLS** (regras escritas no próprio banco); código aberto (dá para hospedar por conta própria no futuro); funciona direto do HTML, sem instalar nada.
- **Contras:** comunidade um pouco menor que a do Firebase; no plano gratuito o projeto é pausado se ficar uma semana sem uso (basta reativar no painel).

### Opção C: Back-end próprio (Node.js + Express + SQLite/PostgreSQL)
- Você escreve o servidor do zero.
- **Prós:** é o que mais ensina como tudo funciona por dentro; controle total.
- **Contras:** muito mais código (rotas, validação, login, senhas, segurança); precisa hospedar e manter um servidor ligado (Render, Railway, Fly.io, VPS...).

### Opção D: PocketBase
- Um único programa que já vem com banco SQLite, API, login e painel.
- **Prós:** simples e leve, ótimo para estudar.
- **Contras:** você mesmo precisa hospedar o programa em algum servidor.

### Comparação rápida

| | Firebase | **Supabase** | Back-end próprio | PocketBase |
|---|---|---|---|---|
| Tipo de banco | NoSQL | **SQL (PostgreSQL)** | Você escolhe | SQL (SQLite) |
| Precisa de servidor próprio? | Não | **Não** | Sim | Sim |
| Funciona direto do HTML? | Sim | **Sim** | Sim (com sua API) | Sim |
| Login pronto | Sim | **Sim** | Você faz | Sim |
| Tempo real | Sim | **Sim** | Você faz | Sim |
| Quanto se aprende de SQL | Pouco | **Muito** | Muito | Médio |
| Dificuldade para começar | Baixa | **Baixa** | Alta | Média |

> Os planos gratuitos e seus limites mudam com o tempo: confira no site de cada serviço antes de decidir.

**Por que Supabase?** Para uma página HTML simples como a deste projeto, ela é a opção que **funciona sem servidor próprio** e, ao mesmo tempo, **ensina SQL e segurança de verdade**.

## 4. Como ficou a solução

A página agora tem **dois modos**, escolhidos por um bloco de configuração no começo do `<script>`:

```js
const CONFIG = {
  SUPABASE_URL: "",        // vazio = MODO LOCAL (como antes)
  SUPABASE_CHAVE_ANON: "", // preenchido = MODO NUVEM (Supabase)
};
```

O cabeçalho da página mostra qual modo está ativo.

### 4.1 O banco de dados: `supabase/esquema.sql`

Duas tabelas:

```
livros                               curtidas
─────────────────────────            ────────────────────
id          (número, automático)     livro_id ──► livros.id
titulo, autor, genero, ano           user_id  ──► quem curtiu
nota (0 a 5), resenha, nome, capa    (um par livro+pessoa só pode existir uma vez)
user_id     (quem postou)
criado_em   (data automática)
```

- As **curtidas ficam numa tabela separada** e não como um número dentro do livro. Assim cada pessoa só curte uma vez, e dá para saber se *você* já curtiu.
- `on delete cascade`: se um livro for apagado, as curtidas dele somem juntas.
- `check (...)`: o próprio banco recusa dados inválidos (ex.: nota 7, título vazio), mesmo que alguém altere o JavaScript.

### 4.2 Segurança: RLS (Row Level Security)

Esta é a parte mais importante do estudo. A chave `anon` do Supabase fica **visível no código da página**, e qualquer pessoa pode copiá-la. Isso é normal e esperado. Quem protege os dados são as **políticas RLS**, regras que o PostgreSQL confere a cada pedido:

| Ação | Quem pode |
|---|---|
| Ler livros e curtidas | Todo mundo |
| Postar um livro | Quem está logado, e só em nome de si mesmo |
| Editar / excluir um livro | Só quem postou |
| Curtir / descurtir | Quem está logado, e só a própria curtida |

Exemplo de uma política:

```sql
create policy "dono pode excluir" on public.livros
  for delete to authenticated
  using (user_id = (select auth.uid()));   -- auth.uid() = id de quem está pedindo
```

> ⚠️ Esconder o botão "Excluir" na página **não é segurança**: alguém pode chamar a API direto. A segurança de verdade está no RLS. Esconder o botão é só para deixar a interface mais agradável.

### 4.3 Login anônimo

Para não obrigar ninguém a criar conta, a página usa o **login anônimo** do Supabase: na primeira visita, o navegador ganha um usuário "sem nome" com um id único, que fica salvo. É esse id que o RLS usa para saber quem é o dono de cada livro.

**Limitação:** se a pessoa limpar o navegador ou trocar de aparelho, ela vira outro usuário e perde o direito de editar os livros antigos. Isso se resolve com login de verdade (veja a seção 7).

### 4.4 A camada de dados no JavaScript

O código foi organizado para que a interface não saiba onde os dados estão. Existem dois objetos com **as mesmas funções**:

```js
const apiLocal = { iniciar, listar, criar, atualizar, excluir, alternarCurtida }; // localStorage
const apiNuvem = { iniciar, listar, criar, atualizar, excluir, alternarCurtida }; // Supabase
const api = usandoNuvem ? apiNuvem : apiLocal;
```

O resto da página só chama `api.criar(...)`, `api.listar()` etc. Esse padrão se chama **adaptador** (ou *repository*): trocar de banco no futuro significa escrever só um novo objeto `api`.

Exemplo do modo nuvem:

```js
// Buscar livros + quem curtiu cada um, mais recentes primeiro
const { data, error } = await sb
  .from("livros")
  .select("*, curtidas(user_id)")
  .order("criado_em", { ascending: false });
```

Isso vira uma chamada HTTP para a API que o Supabase gera automaticamente a partir das tabelas:
`GET https://SEU-PROJETO.supabase.co/rest/v1/livros?select=*,curtidas(user_id)&order=criado_em.desc`

### 4.5 Tempo real

A página "assina" as mudanças nas tabelas. Quando alguém posta ou curte, todas as páginas abertas recarregam a lista sozinhas:

```js
sb.channel("estante")
  .on("postgres_changes", { event: "*", schema: "public", table: "livros" }, aoMudar)
  .subscribe();
```

## 5. Passo a passo para colocar no ar

1. **Crie uma conta** em <https://supabase.com> e clique em **New project**. Escolha um nome, uma senha para o banco e a região mais próxima (ex.: *South America (São Paulo)*).
2. **Crie as tabelas:** no menu lateral, abra **SQL Editor**, cole todo o conteúdo de [`supabase/esquema.sql`](supabase/esquema.sql) e clique em **Run**.
3. **Ative o login anônimo:** **Authentication → Sign In / Providers** → ative **Allow anonymous sign-ins** e salve.
4. **Pegue as chaves:** **Project Settings → API** (ou **Data API**). Copie a **Project URL** e a chave **anon public**.
   > Nunca use a chave `service_role` na página: ela ignora todas as regras de segurança.
5. **Configure a página:** no arquivo `Estante de Livros.html`, preencha o bloco `CONFIG`:
   ```js
   const CONFIG = {
     SUPABASE_URL: "https://abcdefgh.supabase.co",
     SUPABASE_CHAVE_ANON: "eyJhbGciOi...",
   };
   ```
6. **Teste:** abra a página. O cabeçalho deve mostrar **☁️ Modo nuvem**. Poste um livro, depois abra a página numa **janela anônima** (que conta como outra pessoa): o livro deve aparecer lá, sem os botões Editar/Excluir.
7. **Publique (opcional):** use o **GitHub Pages** (no repositório: **Settings → Pages**, escolha a branch). Dica: copie a página para um arquivo sem espaços no nome, como `estante/index.html`, para o endereço ficar mais simples.

Se algo der errado, a página mostra um aviso vermelho com a mensagem do erro. O console do navegador (F12) mostra mais detalhes.

## 6. Como foi testado

- **Banco de dados:** o `esquema.sql` foi executado num PostgreSQL 16 local, com uma simulação do esquema `auth` do Supabase. Testes feitos: o script roda duas vezes sem erro; um usuário **não** consegue apagar nem editar o livro de outro; **não** consegue postar em nome de outro; um visitante sem login **não** consegue postar; as curtidas são contadas certo.
- **Página:** testada no navegador Chromium (Playwright) nos dois modos. O modo nuvem foi testado com uma **imitação** da biblioteca do Supabase (duas abas fazendo papel de dois usuários), porque não havia um projeto Supabase real disponível. Os nomes das funções usadas foram conferidos na biblioteca oficial `@supabase/supabase-js` 2.x.
- **Ainda não testado:** a conexão com um projeto Supabase real. Esse é o passo 6 acima.

## 7. Próximos passos para continuar estudando

1. **Login de verdade** (e-mail ou Google) no lugar do anônimo, para a pessoa manter os livros em qualquer aparelho. O Supabase permite **transformar um usuário anônimo em usuário com e-mail** sem perder os dados.
2. **Capas no Supabase Storage**: hoje a capa vai como texto (base64) dentro da tabela. O certo, em escala maior, é guardar o arquivo no *Storage* e salvar só o endereço.
3. **Proteção contra abuso**: com login anônimo, um robô pode criar muitos usuários e posts. O Supabase permite ativar **CAPTCHA** (hCaptcha/Turnstile) e limitar a frequência de pedidos.
4. **Paginação**: carregar 20 livros por vez em vez de todos (`.range(0, 19)`).
5. **Moderação**: uma coluna `aprovado` e uma política para que só livros aprovados apareçam.
6. **Comparar com o Firebase**: refazer só o objeto `apiNuvem` usando Firestore. Como a interface não muda, é um ótimo exercício para ver as diferenças entre SQL e NoSQL na prática.
7. **Back-end próprio**: refazer a API com Node.js + Express + PostgreSQL, para entender o que o Supabase faz por você.

## 8. Arquivos

| Arquivo | O que é |
|---|---|
| `Estante de Livros.html` | A página (modo local ou nuvem) |
| `supabase/esquema.sql` | Tabelas e regras de segurança para colar no Supabase |
| `ESTUDO-BACKEND.md` | Este estudo |
