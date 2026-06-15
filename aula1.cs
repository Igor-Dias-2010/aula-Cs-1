// desafio 4
bool temChave = false;
bool sabeSenha = false;
bool portaQuebrada = true;
bool podeEntrar = false;

if (temChave || sabeSenha || portaQuebrada)
{
    podeEntrar = true;
}
else
{
    podeEntrar = false;
}

// desafio 5
int vida = 15;
bool temEscudo = false;
bool perigo = false;

if (vida < 20 && !temEscudo)
{
    perigo = true;
}
else
{
    perigo = false;
}

// desafio 6
int mana = 35;
bool conheceMagia = true;
bool podeUsarMagia = false;

if (mana >= 30 && conheceMagia)
{
    podeUsarMagia = true;
}