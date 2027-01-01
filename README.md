# Parking servis

Projekat iz predmeta PRMuIS. Simulacija dispečerskog sistema parking servisa
sa jednim serverom i više klijenata koji rade istovremeno.

**Autori:** Stefan Duka (PR 105/2024) i Sara Samardžić (PR 7/2024)

## Tehnologije
- C#, .NET Framework 4.7.2
- UDP (port 50001) za prijavu klijenata
- TCP (port 51000) za ostalu komunikaciju
- Polling model sa neblokirajućim utičnicama

## Struktura
- `ParkingServis/Server` - unos parkinga, rad sa klijentima, obrada zahteva, statistika
- `ParkingServis/Klijent` - prijava, meni i unos podataka
- `ParkingServis/Zajednicko` - klase koje koriste i server i klijent
- `docs` - skica sistema

## Pokretanje
1. Otvoriti `ParkingServis/ParkingServis.slnx` u Visual Studio-u i uraditi Build.
2. Pokrenuti `Server` i uneti podatke o parkinzima.
3. Kada server ispiše da čeka klijente, pokrenuti jedan ili više projekata `Klijent`.
4. Uneti IP adresu servera, ili samo Enter ako je server na istom računaru.
5. Taster Q na serveru ispisuje ukupnu zaradu i gasi server.

## Mogućnosti
- Zauzimanje mesta; ako ih nema dovoljno, zauzima se koliko je moguće
- Provera broja parkinga i vremena odlaska
- Oslobađanje mesta i račun za svaki započeti sat
- Opcioni podaci o automobilima (najviše 20 po zahtevu)
- Server nastavlja da radi i kada neki klijent prekine vezu

## Skica sistema
![Skica sistema](docs/skica.png)