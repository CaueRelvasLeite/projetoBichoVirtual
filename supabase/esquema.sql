-- =============================================================
-- Estante de Livros — esquema do banco de dados no Supabase
-- Cole este arquivo inteiro no "SQL Editor" do painel do Supabase
-- e clique em "Run". Ele pode ser executado mais de uma vez.
-- =============================================================

-- 1) Tabela de livros ------------------------------------------
create table if not exists public.livros (
  id         bigint generated always as identity primary key,
  titulo     text not null check (char_length(titulo) between 1 and 120),
  autor      text not null check (char_length(autor)  between 1 and 80),
  genero     text not null default 'Outro' check (char_length(genero) <= 40),
  ano        int  check (ano between 0 and 2100),
  nota       int  not null default 0 check (nota between 0 and 5),
  resenha    text not null default '' check (char_length(resenha) <= 2000),
  nome       text not null default 'Anônimo' check (char_length(nome) <= 40),
  -- capa guardada como texto (data URL JPEG de ~240x360, uns 20–40 KB)
  capa       text check (capa is null or char_length(capa) <= 200000),
  -- quem postou: preenchido automaticamente com o usuário logado
  user_id    uuid not null default auth.uid() references auth.users (id) on delete cascade,
  criado_em  timestamptz not null default now()
);

-- 2) Tabela de curtidas (uma por pessoa por livro) ----------------
create table if not exists public.curtidas (
  livro_id  bigint not null references public.livros (id) on delete cascade,
  user_id   uuid   not null default auth.uid() references auth.users (id) on delete cascade,
  primary key (livro_id, user_id)
);

-- 3) Row Level Security (RLS) ------------------------------------
-- Sem RLS, qualquer pessoa com a chave pública poderia apagar tudo.
-- Com RLS ligada, NADA é permitido até que uma política libere.
alter table public.livros   enable row level security;
alter table public.curtidas enable row level security;

drop policy if exists "todos podem ler livros"        on public.livros;
drop policy if exists "logados podem postar"          on public.livros;
drop policy if exists "dono pode editar"              on public.livros;
drop policy if exists "dono pode excluir"             on public.livros;
drop policy if exists "todos podem ler curtidas"      on public.curtidas;
drop policy if exists "logados podem curtir"          on public.curtidas;
drop policy if exists "logados podem descurtir"       on public.curtidas;

create policy "todos podem ler livros" on public.livros
  for select using (true);

create policy "logados podem postar" on public.livros
  for insert to authenticated
  with check (user_id = (select auth.uid()));

create policy "dono pode editar" on public.livros
  for update to authenticated
  using (user_id = (select auth.uid()))
  with check (user_id = (select auth.uid()));

create policy "dono pode excluir" on public.livros
  for delete to authenticated
  using (user_id = (select auth.uid()));

create policy "todos podem ler curtidas" on public.curtidas
  for select using (true);

create policy "logados podem curtir" on public.curtidas
  for insert to authenticated
  with check (user_id = (select auth.uid()));

create policy "logados podem descurtir" on public.curtidas
  for delete to authenticated
  using (user_id = (select auth.uid()));

-- 4) Tempo real: avisa as páginas abertas quando algo muda ----------
do $$
begin
  if exists (select 1 from pg_publication where pubname = 'supabase_realtime') then
    begin
      alter publication supabase_realtime add table public.livros, public.curtidas;
    exception when duplicate_object then null;  -- já estava adicionada
    end;
  end if;
end $$;
