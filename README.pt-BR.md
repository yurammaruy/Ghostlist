# Ghostlist

Plugin [Dalamud](https://github.com/goatcorp/Dalamud) para FINAL FANTASY XIV que mostra **há quanto tempo cada amigo está sem entrar no jogo** e permite **remover amigos inativos** da lista, um por vez e com confirmação.

## Idiomas

Interface em **português (padrão), inglês, japonês, alemão e francês**, na aba *Idioma*.

## Como funciona o "visto por último"

O jogo informa quem está online agora, não a data do último login. O Ghostlist anota o momento em que vê cada amigo online ou ficando offline e guarda localmente. Amigos que ainda não foram vistos online aparecem como **No data yet** até entrarem no jogo com o plugin ativo.

## Instalação

Adicione o repositório personalizado no Dalamud (`/xlsettings` > Experimental > Repositórios personalizados):

```
https://raw.githubusercontent.com/yurammaruy/Ghostlist/main/repo.json
```

Abra com `/ghostlist`.

## Estado atual

A interface, o rastreamento e a confirmação estão prontos. Falta validar a leitura da lista contra o FFXIVClientStructs atual e ligar o botão **Remove** à função do jogo (veja `GameFriendSource.cs`).

## Aviso

Plugins de terceiros não são suportados pela Square Enix. Use por sua conta e risco.
