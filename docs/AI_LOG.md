# Dziennik pracy z AI

Jak AI było używane przy tworzeniu gry. Jeden wpis na każdą funkcję lub większą zmianę.

**Narzędzia:** Claude Code (kod), [nazwa generatora] (tekstury, ikony, grafika tytułowa).

---

## Szablon wpisu

### RRRR-MM-DD — [nazwa funkcji]

- **Cel:** co miało powstać.
- **Narzędzie:** Claude Code / generator grafiki.
- **Kluczowe prompty:** 1–3 najważniejsze, skrócone.
- **Co AI zrobiło dobrze:**
- **Co trzeba było poprawić ręcznie:** błędy, halucynacje API, poprawki w edytorze.
- **Czas:** około X h.
- **Commit:** `hash` lub link.

---

## 2026-11-13 — Zarys projektu i konfiguracja repo

- **Cel:** wybór tematu gry, zakres MVP, architektura, harmonogram, pliki startowe repo.
- **Narzędzie:** Claude (czat).
- **Kluczowe prompty:** „zaproponuj gry do zrobienia w Unity w 2 miesiące”, „ciężko będzie zrobić symulator budowania domu?”, odpowiedzi na pytania o zakres.
- **Co AI zrobiło dobrze:** podział na MVP i rozszerzenia, uproszczenie ścian do modułów na siatce, ostrzeżenie o licencjach Asset Store.
- **Co trzeba było poprawić ręcznie:**
- **Efekt:** `docs/GDD.md`, `CLAUDE.md`, `.gitignore`, `.gitattributes`, `LICENSE`, `README.md`.

## 2026-11-13 — Projekt Unity, kontroler FPP, siatka i GridCursor

- **Cel:** projekt Unity w repo, chodzenie w pierwszej osobie, siatka 1 × 1 m na działce 50 × 50 m, podświetlenie kratki i krawędzi, na które patrzy gracz.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** sklonowanie repo i przeczytanie `CLAUDE.md` i GDD, „mam projekt zrobiony”, akceptacja planu z rozmiarem działki 50 × 50 m.
- **Co AI zrobiło dobrze:** przeniosło szablon Unity do repo i posprzątało pliki przykładowe; rozdzieliło czystą matematykę siatki (`GridMath`, osobny `.asmdef`, testy EditMode) od komponentów sceny; zamiast ręcznie edytować plik `.unity` napisało skrypt edytora `HouseBuilder → Utwórz scenę testową`, który sam buduje scenę.
- **Co trzeba było poprawić ręcznie:** push na GitHuba wymagał jednorazowego logowania w przeglądarce. Unity przy pierwszym otwarciu poprosiło o aktualizację materiałów URP (zaakceptowane). Jednorazowy skrypt Unity Hub (`HubForceResolve.cs`) nie usunął się sam, więc trzeba go było skasować.
- **Czas:** około 1 h.
- **Commit:** `feat: kontroler FPP, siatka działki i GridCursor`.

## 2026-12-04 — BuildingData i CommandStack (cofnij / ponów)

- **Cel:** model danych domu (kondygnacje, kratki, moduły ścian) i wzorzec Command z historią cofnij / ponów, zanim powstanie pierwsze narzędzie.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** „zróbmy BuildingData i CommandStack”, akceptacja planu z `internal` i osobnym `.asmdef` na komendy.
- **Co AI zrobiło dobrze:** zasadę „dane zmieniają się tylko przez komendy” wymusza kompilator (`internal` + `InternalsVisibleTo`), a nie tylko umowa; komendy zapamiętują, co faktycznie zmieniły, więc cofnięcie prostokąta nachodzącego na fundament usuwa tylko nowe kratki; puste komendy nie trafiają do historii; 21 testów EditMode.
- **Co trzeba było poprawić ręcznie:** pierwsze uruchomienie testów z konsoli nie poszło, bo edytor był otwarty; trzeba go było zamknąć. Unity przy okazji zaktualizowało ustawienia URP (osobny commit).
- **Czas:** około 0,5 h.
- **Commit:** `feat: model danych domu i CommandStack z cofaniem`.

## 2026-12-04 — Narzędzie fundamentu (krok 1)

- **Cel:** rysowanie fundamentu prostokątami z dwóch kliknięć (dodaj, Ctrl = odejmij), podgląd z wymiarami, płyta fundamentu na scenie, cofnij / ponów pod Ctrl+Z / Ctrl+Y.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** „zróbmy narzędzie fundamentu”, akceptacja planu z podziałem na dwa kroki (linie pomocnicze osobno) i płytą 0,15 m.
- **Co AI zrobiło dobrze:** `CellRect` i `OutlineService` jako czysta logika z testami (obrys od razu do wykorzystania przy ścianach zewnętrznych); widok odbudowuje tylko zmienioną kondygnację; zauważyło, że siatka i kursor muszą leżeć na wierzchu płyty, żeby podświetlenie nie rozjeżdżało się z liniami; klik łapiący mysz nie zaczyna prostokąta.
- **Co trzeba było poprawić ręcznie:** testy z konsoli nie ruszyły przy otwartym edytorze, więc poszły z Test Runnera; ręczny import TMP Essential Resources; podana przez AI przewidywana liczba testów była błędna (63 zamiast 55).
- **Czas:** około 1 h.
- **Commit:** `feat: rysowanie fundamentu prostokątami`.

## 2026-12-04 — Linie pomocnicze fundamentu (krok 2)

- **Cel:** podczas rysowania prostokąta przedłużać krawędzie istniejącej płyty, żeby łatwo wyrównać nowy prostokąt do starego.
- **Narzędzie:** Claude Code (praca samodzielna w czasie przerwy).
- **Kluczowe prompty:** „możesz działać i zrobić jakieś dodatkowe rzeczy, idę na przerwę”.
- **Co AI zrobiło dobrze:** linie liczone w modelu z obrysu (`GuideLines`, testy), linia, na której leży bok prostokąta, podświetlona na żółto; przy otwartym edytorze sprawdziło kompilację kompilatorem z instalacji Unity i odpaliło testy logiki własnym runnerem na Mono z Unity; po zgłoszeniu błędu znalazło przyczynę w logu edytora.
- **Co trzeba było poprawić ręcznie:** scena została zbudowana starą wersją buildera (menu kliknięte przed rekompilacją), przez co narzędzie wywalało się na starcie; AI dodało sprawdzanie referencji z czytelnym komunikatem, a scenę trzeba było przebudować.
- **Czas:** około 0,5 h.
- **Commit:** `feat: linie pomocnicze przy rysowaniu fundamentu`.

## 2026-12-04 — Ściany zewnętrzne z obrysu, tryb budowy (krok 1 ścian)

- **Cel:** ściany zewnętrzne generowane razem z fundamentem, tryb spacer / budowa pod B, przełączanie narzędzi klawiszami, napis z trybem w HUD.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** „leć dalej”, akceptacja planu z regułą „zmieniają się tylko krawędzie dotknięte zmianą płyty” i grubością ścian 0,2 m.
- **Co AI zrobiło dobrze:** płyta i ściany zmieniają się jedną komendą (`EditFootprintCommand`), więc Ctrl+Z cofa oba naraz; ręcznie usunięta ściana nie odrasta; słupki w narożnikach liczone w modelu (`WallJoints`) zamiast wyszczerbionych rogów; zauważyło, że zewnętrzna połowa ściany wisiałaby 15 cm nad trawą, i puściło ściany od spodu płyty; scenę przebudowało i testy odpaliło samo z konsoli (76/76).
- **Co trzeba było poprawić ręcznie:** budowanie sceny z konsoli nie działało, bo okno „Zbudować od nowa?” w trybie wsadowym zwraca „Anuluj”; AI pominęło pytanie w trybie wsadowym. Na koniec zajęć nie było czasu sprawdzić ścian w trybie Play — do zrobienia na początku następnej sesji.
- **Czas:** około 1 h.
- **Commit:** `feat: ściany zewnętrzne z obrysu i tryb budowy`.

## 2026-12-11 — Zmiana stylu graficznego (kroki 1–7 z docs/kroki/kroki.txt)

- **Cel:** odejście od szarych kostek na rzecz bajkowego, pastelowego stylu: paleta kolorów, matowe materiały, gradientowe niebo, ciepłe światło z mgłą i post-processingiem, zaokrąglone ściany z oknami i drzwiami.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** lista kroków w `docs/kroki/kroki.txt`; „zróbmy najpierw krok 5 na szarych kostkach”, żeby zatwierdzić światło przed kolorami; akceptacja planu każdego kroku przed implementacją.
- **Co AI zrobiło dobrze:** wszystkie ustawienia stylu tworzą skrypty edytora z menu `HouseBuilder/Art`, a nie ręczne klikanie, więc da się je odtworzyć; kolory w jednym miejscu (`ArtPalette`); scena testu światła z szarymi bryłami i domkiem ze wszystkimi modułami ścian; ściany na jednej linii łączone w odcinki (`WallRuns`), co usunęło rowki co metr i słupki w narożnikach; ramy okien na licu ściany, więc nie zwężają przejścia; przy otwartym edytorze sprawdziło kompilację i testy poza Unity (97/98, ostatni wymaga prawdziwego `Mesh`).
- **Co trzeba było poprawić ręcznie:** w scenie testu światła nie dało się chodzić, bo była tam nieruchoma kamera; AI dodało gracza. Pozornie „przybliżona” kamera i „gruby fundament” okazały się suwakiem Scale 2.2x w oknie Game i ścianami wyższymi od oczu gracza, a nie błędem w kodzie.
- **Czas:** około 2 h.
- **Commity:** `feat: styl oświetlenia, mgła i post-processing`, `docs: kierunek graficzny w ART.md`, `feat: paleta kolorów ArtPalette`, `feat: stylizowane materiały z palety`, `feat: skybox gradientowy`, `feat: zaokrąglone ściany, okna i drzwi`, `docs: plan toon shadingu i trawy`.

## 2026-12-11 — Ściany, gumka, pasek narzędzi, okna i drzwi

- **Cel:** domknąć budowanie parteru: ściany stawiane ręcznie, gumka, pasek narzędzi na dole ekranu, okna i drzwi z wariantami oraz otwieranymi skrzydłami.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** „zróbmy ściany i okna z drzwiami, resztę dodaj do nowego pliku kroków”; „zrób otwieranie drzwi, to podstawa”; „gdy postawię ścianę, od razu mogę robić kolejną”; „dodaj na dole prosty wybór narzędzi, pasujący do naszej gry”.
- **Co AI zrobiło dobrze:** logika linii ściany (`WallLine`), wariantów i ustawień drzwi w Model z testami (108 testów przechodzi poza Unity); całą linię ściany cofa jeden Ctrl+Z; wybór ściany promieniem w jej lico (`WallPicker`), wspólny dla gumki, okien i drzwi; podgląd drzwi pokazuje skrzydło otwarte, więc widać zawias i kierunek przed postawieniem; skrzydła drzwi jako osobne obiekty, które zachowują stan otwarcia przy przebudowie ściany; pasek narzędzi w kolorach palety, kółko myszy pomija puste sloty; resztę MVP rozpisało w `docs/kroki/kroki-2.txt`.
- **Co trzeba było poprawić ręcznie:** zrezygnowałem z automatycznych ścian zewnętrznych z obrysu fundamentu, bo wolę stawiać wszystkie ściany sam; dopisałem rysowanie ścian łańcuchem i pasek narzędzi. AI samo dodało do palety ciemny kolor tekstu (UiText), bo żaden z istniejących nie był czytelny na jasnych slotach.
- **Czas:** około 2 h.
- **Commity:** `feat: ściany stawiane ręcznie`, `feat: gumka do ścian`, `feat: pasek narzędzi`, `feat: wstawianie okien i drzwi z otwieraniem`, `docs: postęp i dziennik AI`.

## 2026-12-28 — Piętro, schody, dach, zapis i menu (domknięcie MVP)

- **Cel:** wszystkie brakujące funkcje MVP: druga kondygnacja, schody, dach płaski i dwuspadowy, zapis do JSON, menu główne i pauza.
- **Narzędzie:** Claude Code (praca samodzielna przez około 30 minut, na osobnej gałęzi).
- **Kluczowe prompty:** „znajdź sobie zadań na około 30 minut i działaj ciągle, ja wrócę i będziemy ewentualnie poprawiać”, „rób commity po kolei”.
- **Co AI zrobiło dobrze:** dach pamięta tylko jedną kratkę i sam dopasowuje się do obrysu; wczytanie zapisu jest zwykłą komendą, więc Ctrl+Z cofa je jak każdą inną zmianę; uszkodzony plik zapisu jest odrzucany w całości; poza testami EditMode grę sprawdzał tymczasowy skrypt w trybie Play (wejście gracza po schodach, kliknięcia narzędziami, przejścia między menu, zrzuty ekranu).
- **Co AI zrobiło źle i samo poprawiło:** otwór w stropie był za krótki i gracz uderzał głową w sufit na pierwszych stopniach; pod szczytem dachu była szpara; po usunięciu fundamentu piętro zostawało w powietrzu; celownik był widoczny na menu pauzy.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Czas:** około 0,5 h.
- **Commity:** od `feat: przełączanie kondygnacji i strop z obrysu parteru` do `docs: postęp i dziennik AI`.

## 2026-12-28 — Otoczenie, płot z furtką i plan rozbudowy (etap 1 po MVP)

- **Cel:** zrobić z pustej działki miejsce, w którym chce się być: trawa na wietrze, drzewa, wzgórza, chmury i płot z furtką. Do tego plik zadań graficznych dla Codexa i plan dalszych etapów, ze zleceniami jako celem gry.
- **Narzędzie:** Claude Code.
- **Kluczowe prompty:** „uważam, że to za mało na projekt gry, potrzeba więcej rzeczy, np. podłączenie Codexa, żeby były lepsze grafiki”; „zacznij od otoczenia i przygotuj plik dla Codexa”.
- **Co AI zrobiło dobrze:** całe otoczenie powstaje w kodzie z palety kolorów, bez zewnętrznych modeli; trawa jest rysowana instancjami i znika pod fundamentem; rysowanie linii ściany i płotu ma wspólny kod (`LineTool`); zapisy sprzed płotu nadal się wczytują.
- **Co AI zrobiło źle i samo poprawiło:** w menu głównym drzewa zasłaniały podpowiedzi klawiszy, widać to było dopiero na zrzucie ekranu.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** od `docs: zadania graficzne dla Codexa` do `docs: etap 1 i plan rozbudowy`.

## 2026-12-28 — Zlecenia i pierwsza tekstura z Codexa (etap 5, początek etapu 2)

- **Cel:** dać grze cel (zlecenia oceniane w gwiazdkach) i sprawdzić na jednym obrazku, czy Codex nadaje się do tekstur.
- **Narzędzie:** Claude Code; tekstura dachówki: Codex (wbudowane generowanie obrazów), uruchamiany przez Claude Code z konsoli.
- **Kluczowe prompty:** „tak, uruchom codexa i zrób dachówkę”; „możesz też zacząć robić kolejne rzeczy”. Prompt tekstury jest w `docs/CODEX_GRAFIKI.md`, a przebieg w `Assets/_Project/Art/AI/PROMPTY.md`.
- **Co AI zrobiło dobrze:** cele zleceń to czysty kod na `BuildingData`, więc testy budują wzorcowy dom i sprawdzają, że każde zlecenie da się zrobić na 3 gwiazdki; zlecenia mają osobne zapisy; tekstura jest prawie biała i mnoży się przez kolor z palety, więc jedna wystarcza na wszystkie kolory dachu.
- **Co AI zrobiło źle i samo poprawiło:** pierwsza wersja dachówki z Codexa była brzoskwiniowa i zbyt mocno cieniowana, mimo że prompt prosił o jasną szarość.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** `feat: zlecenia oceniane w gwiazdkach`, `feat: dachówka na dachu dwuspadowym`.

## 2026-12-28 — Cztery tekstury z Codexa i malowanie ścian (etap 2, początek etapu 3)

- **Cel:** dać domowi prawdziwe materiały (deski, kostka, tynk, cegła) i pozwolić graczowi wybrać wykończenie ścian.
- **Narzędzie:** Claude Code; tekstury: Codex (wbudowane generowanie obrazów), cztery zadania uruchomione równolegle przez Claude Code.
- **Kluczowe prompty:** „tak, uruchom codexa i zrób te 4 tekstury”. Prompty tekstur są w `Assets/_Project/Art/AI/PROMPTY.md`.
- **Co AI zrobiło dobrze:** wykończenie jest częścią danych ściany, więc działa z cofaniem, zapisem i wstawianiem okien; stare zapisy wczytują się z tynkiem kremowym; jednym kliknięciem można pomalować moduł, ścianę albo kondygnację.
- **Co AI zrobiło źle i samo poprawiło:** pierwszy tynk z Codexa miał fale jak dachówka; sufit pod dachem przejmował cegłę ze ścian; podpis narzędzia chował się w ścianie piętra. Dwa ostatnie błędy były widoczne dopiero na zrzutach ekranu.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** `feat: malowanie ścian i tekstury z Codexa`.

## 2026-12-28 — Ikony, grafika tytułowa, nowe okna i drzwi (koniec etapu 2)

- **Cel:** zastąpić napisy na pasku narzędzi ikonami, dać menu prawdziwą grafikę tytułową i dołożyć okna i drzwi.
- **Narzędzie:** Claude Code; obrazy: Codex, dziesięć zadań po pięć naraz.
- **Kluczowe prompty:** wspólny opis stylu, kąta i światła dla wszystkich ikon, żeby wyglądały jak jeden zestaw (`Assets/_Project/Art/AI/PROMPTY.md`).
- **Co AI zrobiło dobrze:** wszystkie obrazy udały się w pierwszej próbie i pasują do siebie; ikony na jednolitym tle dało się czysto wyciąć; pasek i menu działają też bez plików graficznych.
- **Co AI zrobiło źle i samo poprawiło:** Codex zgubił gotową ikonę okna i trzeba ją było odszukać w jego folderze; biały płot ginął na jasnym pasku; lista zleceń zlewała się z grafiką tytułową.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** `feat: nowe okna i drzwi, ikony narzędzi i grafika tytułowa`.

## 2026-12-28 — Bajkowe menu, drewniany interfejs i ustawienia

- **Cel:** bardziej bajkowa grafika menu, przyciski i ramki z desek, osobny ekran ustawień z legendą klawiszy.
- **Narzędzie:** Claude Code; pięć obrazów: Codex.
- **Kluczowe prompty:** „pozmieniaj menu główne, daj ustawienia i tam ma być legenda przycisków, chcę lepszą grafikę, bardziej bajkową, a przyciski i ramka wybierania mają być w stylu desek drewna”.
- **Co AI zrobiło dobrze:** ten sam ekran ustawień działa w menu głównym i w pauzie; deski są cięte na części, więc nie rozciągają się na końcach; ustawienia zapamiętują się między uruchomieniami.
- **Co AI zrobiło źle i samo poprawiło:** napisy na drewnie były mało czytelne, a szpary między deskami przecinały tekst; pomogło rozjaśnienie środka i ciemniejszy kolor napisów.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** `feat: bajkowe menu z desek i ustawienia`.

## 2026-12-28 — Powrót do pierwszego tła menu i nowa czcionka

- **Cel:** poprawki po obejrzeniu menu: „poprzednie tło było lepsze, wróć do tamtego, poza tym jest git, ale czcionka mi nie pasuje”.
- **Narzędzie:** Claude Code.
- **Co AI zrobiło dobrze:** porównało cztery darmowe kroje na polskich znakach przed wyborem; dwa odpadły, bo nie miały „ą, ę, ń”.
- **Decyzja autora:** bardziej szczegółowe, bajkowe tło z Codexa odrzucone; zostaje pierwsza grafika tytułowa.
- **Commity:** `feat: czcionka Mali i pierwsze tło menu`.

## 2026-12-29 — Zachód słońca, prawdziwe dachówki i wybór nad paskiem

- **Cel:** uwagi autora po graniu: wielkie „T” przy stawianiu dachu, wybór rodzaju ma być nad paskiem narzędzi, świat ma być tak bajkowy jak obrazek w menu, dachówki o ładnych kształtach, mniej jednolicie, światło jak przy zachodzie słońca.
- **Narzędzie:** Claude Code (bez nowych grafik z Codexa, wszystkie kształty powstają w kodzie).
- **Co AI zrobiło dobrze:** usunęło napisy wiszące w świecie gry i zastąpiło je jedną drewnianą tabliczką wspólną dla wszystkich narzędzi; dachówki to osobne bryły w trzech odcieniach, a kolizje i podgląd zostały przy prostej bryle dachu.
- **Co AI zrobiło źle i samo poprawiło:** pierwsza wersja zachodu zrobiła z trawy musztardę; tabliczka była węższa niż tekst; po zmianie palety materiały zostały przy starych kolorach; sufit piętra był oliwkowy od światła odbitego od trawy. Wszystko wyszło dopiero na zrzutach ekranu.
- **Co trzeba było poprawić ręcznie:** (do uzupełnienia po teście w edytorze)
- **Commity:** `feat: zachód słońca, bryłowe dachówki i wybór nad paskiem`.
