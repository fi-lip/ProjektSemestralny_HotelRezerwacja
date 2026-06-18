# ProjektSemestralny_HotelRezerwacja

## Opis projektu

Aplikacja konsolowa napisana w jezyku C#, sluzaca do zarzadzania rezerwacjami pokojow w hotelu. Program zostal stworzony jako projekt semestralny i pozwala na symulacje procesu rezerwacji dla pieciu dostepnych pokojow hotelowych. Wszystkie dane podczas dzialania programu sa przetwarzane w pamieci podrecznej (RAM).

## Lista funkcji

- **Podglad stanu hotelu:** Wyswietlanie listy wszystkich pokojow oraz ich aktualnego statusu (informacja czy pokoj jest wolny, czy zarezerwowany).
- **Rezerwacja pokoju:** Mozliwosc wyboru konkretnego numeru pokoju z puli dostepnych pokojow.
- **Walidacja czasu pobytu:** Pobieranie liczby dni rezerwacji z ograniczeniem akceptowanego zakresu (od 1 do 30 dni).
- **Wybor metody platnosci:** Obsluga dwoch form platnosci: gotowka na miejscu lub karta online.
- **Kalkulacja kosztow:** Automatyczne obliczanie ostatecznej ceny rezerwacji na podstawie ceny bazowej wynoszacej 350 zl za dobe.
- **Odpornosc na bledy danych wejsciowych:** Zastosowanie metody `int.TryParse` zabezpiecza program przed wylaczeniem sie w przypadku wprowadzenia przez uzytkownika znaku tekstowego zamiast liczby.

## Informacja o wykonanych elementach dodatkowych

- OOP (Programowanie Obiektowe)

## Instrukcja uruchomienia

### Wymagania wstepne

- Zainstalowane srodowisko .NET SDK (wersja 10.0 lub nowsza).

### Uruchomienie programu

1. Otworz terminal w folderze glownym projektu (w ktorym znajduje sie plik projektu `.csproj` lub plik rozwiazania `.slnx`).
2. Wykonaj nastepujaca komende:
   ```bash
   dotnet run
   ```
