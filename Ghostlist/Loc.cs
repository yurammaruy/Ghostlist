using System.Collections.Generic;

namespace Ghostlist;

/// <summary>Languages offered by the FFXIV client (plus Portuguese, the plugin default).</summary>
public enum Lang { Pt, En, Ja, De, Fr }

/// <summary>
/// Tiny localization table. To add a language: add it to <see cref="Lang"/>, to
/// <see cref="Languages"/>, and copy one block of <see cref="Table"/>. Missing keys fall back to
/// English, then to the key itself.
/// </summary>
public static class Loc
{
    public static Lang Current { get; set; } = Lang.Pt;

    public static readonly (Lang Id, string Native)[] Languages =
    {
        (Lang.Pt, "Português (Brasil)"),
        (Lang.En, "English"),
        (Lang.Ja, "日本語"),
        (Lang.De, "Deutsch"),
        (Lang.Fr, "Français"),
    };

    public static string T(string key) =>
        Lookup(Current, key) ?? Lookup(Lang.En, key) ?? key;

    public static string T(string key, params object[] args) =>
        string.Format(T(key), args);

    private static string? Lookup(Lang l, string key) =>
        Table.TryGetValue(l, out var d) && d.TryGetValue(key, out var v) ? v : null;

    private static readonly Dictionary<Lang, Dictionary<string, string>> Table = new()
    {
        [Lang.Pt] = new()
        {
            ["tab.friends"] = "Amigos",
            ["tab.language"] = "Idioma",
            ["friends.count"] = "{0} amigos",
            ["friends.split"] = "· {0} offline · {1} online",
            ["search.hint"] = "Buscar nome…",
            ["min.days"] = "mín. de dias offline",
            ["hide.nodata"] = "ocultar 'Sem dados'",
            ["empty"] = "Ainda não há dados. Entre com um personagem e abra a lista de amigos do jogo uma vez.",
            ["col.name"] = "Nome",
            ["col.world"] = "Mundo",
            ["col.lastseen"] = "Visto por último",
            ["btn.remove"] = "Remover",
            ["btn.cancel"] = "Cancelar",
            ["confirm.title"] = "Remover amigo?",
            ["confirm.text"] = "Remover {0} ({1}) da sua lista de amigos?",
            ["confirm.warn"] = "Não dá para desfazer. Será preciso enviar um novo pedido.",
            ["status.removed"] = "{0} foi removido.",
            ["status.notwired"] = "A remoção ainda não está ligada nesta versão (veja GameFriendSource.TryRemove).",
            ["t.nodata"] = "Sem dados",
            ["t.online"] = "Online agora",
            ["t.min"] = "há {0} min",
            ["t.hour"] = "há {0} h",
            ["t.day"] = "há {0} dias",
            ["t.month"] = "há {0} meses",
            ["t.year"] = "há {0} anos",
            ["lang.label"] = "Idioma da interface",
            ["lang.note"] = "O padrão é português. A escolha fica salva na configuração do plugin.",
        },
        [Lang.En] = new()
        {
            ["tab.friends"] = "Friends",
            ["tab.language"] = "Language",
            ["friends.count"] = "{0} friends",
            ["friends.split"] = "· {0} offline · {1} online",
            ["search.hint"] = "Search name…",
            ["min.days"] = "min days offline",
            ["hide.nodata"] = "hide 'No data yet'",
            ["empty"] = "No friend data yet. Log in to a character and open the in-game friend list once.",
            ["col.name"] = "Name",
            ["col.world"] = "World",
            ["col.lastseen"] = "Last seen",
            ["btn.remove"] = "Remove",
            ["btn.cancel"] = "Cancel",
            ["confirm.title"] = "Remove friend?",
            ["confirm.text"] = "Remove {0} ({1}) from your friend list?",
            ["confirm.warn"] = "This cannot be undone. They will need to send a new request.",
            ["status.removed"] = "Removed {0}.",
            ["status.notwired"] = "Removing friends is not wired up in this build yet (see GameFriendSource.TryRemove).",
            ["t.nodata"] = "No data yet",
            ["t.online"] = "Online now",
            ["t.min"] = "{0} min ago",
            ["t.hour"] = "{0} h ago",
            ["t.day"] = "{0} days ago",
            ["t.month"] = "{0} months ago",
            ["t.year"] = "{0} years ago",
            ["lang.label"] = "Interface language",
            ["lang.note"] = "Portuguese is the default. Your choice is saved in the plugin config.",
        },
        [Lang.Ja] = new()
        {
            ["tab.friends"] = "フレンド",
            ["tab.language"] = "言語",
            ["friends.count"] = "フレンド {0} 人",
            ["friends.split"] = "· オフライン {0} · オンライン {1}",
            ["search.hint"] = "名前で検索…",
            ["min.days"] = "最低オフライン日数",
            ["hide.nodata"] = "「データなし」を隠す",
            ["empty"] = "フレンドのデータがありません。キャラクターでログインし、ゲーム内のフレンドリストを一度開いてください。",
            ["col.name"] = "名前",
            ["col.world"] = "ワールド",
            ["col.lastseen"] = "最終ログイン",
            ["btn.remove"] = "削除",
            ["btn.cancel"] = "キャンセル",
            ["confirm.title"] = "フレンドを削除しますか？",
            ["confirm.text"] = "{0}（{1}）をフレンドリストから削除しますか？",
            ["confirm.warn"] = "この操作は元に戻せません。再度フレンド申請が必要になります。",
            ["status.removed"] = "{0} を削除しました。",
            ["status.notwired"] = "このバージョンでは削除機能はまだ接続されていません（GameFriendSource.TryRemove を参照）。",
            ["t.nodata"] = "データなし",
            ["t.online"] = "オンライン",
            ["t.min"] = "{0}分前",
            ["t.hour"] = "{0}時間前",
            ["t.day"] = "{0}日前",
            ["t.month"] = "{0}か月前",
            ["t.year"] = "{0}年前",
            ["lang.label"] = "表示言語",
            ["lang.note"] = "既定はポルトガル語です。選択はプラグインの設定に保存されます。",
        },
        [Lang.De] = new()
        {
            ["tab.friends"] = "Freunde",
            ["tab.language"] = "Sprache",
            ["friends.count"] = "{0} Freunde",
            ["friends.split"] = "· {0} offline · {1} online",
            ["search.hint"] = "Namen suchen…",
            ["min.days"] = "Mindestdauer offline (Tage)",
            ["hide.nodata"] = "„Keine Daten“ ausblenden",
            ["empty"] = "Noch keine Freundesdaten. Melde dich mit einem Charakter an und öffne einmal die Freundesliste im Spiel.",
            ["col.name"] = "Name",
            ["col.world"] = "Welt",
            ["col.lastseen"] = "Zuletzt gesehen",
            ["btn.remove"] = "Entfernen",
            ["btn.cancel"] = "Abbrechen",
            ["confirm.title"] = "Freund entfernen?",
            ["confirm.text"] = "{0} ({1}) aus der Freundesliste entfernen?",
            ["confirm.warn"] = "Das lässt sich nicht rückgängig machen. Es muss eine neue Anfrage gesendet werden.",
            ["status.removed"] = "{0} wurde entfernt.",
            ["status.notwired"] = "Das Entfernen ist in dieser Version noch nicht angebunden (siehe GameFriendSource.TryRemove).",
            ["t.nodata"] = "Keine Daten",
            ["t.online"] = "Jetzt online",
            ["t.min"] = "vor {0} Min.",
            ["t.hour"] = "vor {0} Std.",
            ["t.day"] = "vor {0} Tagen",
            ["t.month"] = "vor {0} Monaten",
            ["t.year"] = "vor {0} Jahren",
            ["lang.label"] = "Oberflächensprache",
            ["lang.note"] = "Standard ist Portugiesisch. Die Auswahl wird in der Plugin-Konfiguration gespeichert.",
        },
        [Lang.Fr] = new()
        {
            ["tab.friends"] = "Amis",
            ["tab.language"] = "Langue",
            ["friends.count"] = "{0} amis",
            ["friends.split"] = "· {0} hors ligne · {1} en ligne",
            ["search.hint"] = "Rechercher un nom…",
            ["min.days"] = "jours hors ligne (min.)",
            ["hide.nodata"] = "masquer « Aucune donnée »",
            ["empty"] = "Aucune donnée d'amis pour l'instant. Connectez un personnage et ouvrez une fois la liste d'amis en jeu.",
            ["col.name"] = "Nom",
            ["col.world"] = "Monde",
            ["col.lastseen"] = "Dernière connexion",
            ["btn.remove"] = "Retirer",
            ["btn.cancel"] = "Annuler",
            ["confirm.title"] = "Retirer cet ami ?",
            ["confirm.text"] = "Retirer {0} ({1}) de votre liste d'amis ?",
            ["confirm.warn"] = "Action irréversible. Il faudra envoyer une nouvelle demande.",
            ["status.removed"] = "{0} a été retiré.",
            ["status.notwired"] = "Le retrait n'est pas encore branché dans cette version (voir GameFriendSource.TryRemove).",
            ["t.nodata"] = "Aucune donnée",
            ["t.online"] = "En ligne",
            ["t.min"] = "il y a {0} min",
            ["t.hour"] = "il y a {0} h",
            ["t.day"] = "il y a {0} j",
            ["t.month"] = "il y a {0} mois",
            ["t.year"] = "il y a {0} an(s)",
            ["lang.label"] = "Langue de l'interface",
            ["lang.note"] = "Le portugais est la langue par défaut. Le choix est enregistré dans la configuration du plugin.",
        },
    };
}
