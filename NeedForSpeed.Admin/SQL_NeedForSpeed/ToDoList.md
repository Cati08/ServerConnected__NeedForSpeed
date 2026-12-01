
# 📋 ADMIN – Modifiche e miglioramenti

## 🚗 MacchinaPage
- [x] Specificare le unità di misura dei valori visualizzati.
- [x] Rimuovere la visualizzazione dei colori.
- [x] Inserire una **DropDownList** per la selezione del tipo di macchina.
- [x] Rimuovere i filtri relativi a velocità, carburante e agli altri parametri tecnici.
- [x] Aggiungere in `ModalitaNitro` una descrizione esplicativa del funzionamento del nitro, seguendo lo stesso approccio utilizzato per la partecipazione ai campionati in `MacchinePiste`.
- [ ] Aggiungere all'interno del dettaglio la DropDownList delle scuderie (se si seleziona una certa scuderia si può selezionare soltanto i piloti appartenenti a quella scuderia, e viceversa)
- [ ] Filtro della Scuderia con DropDownList

## 🏁 Piste
- [x] Inserire una **DropDownList** per la selezione del tipo di terreno.
- [x] Rimuovere il filtro relativo alla lunghezza della pista.
- [x] Specificare le unità di misura dei valori visualizzati.
- [x] Filtri personalizzati (LUNGHEZZA > 500 || LUNGHEZZA <1650)

## 👤 Piloti
- [x] Aggiungere un sistema di **esperienza** per i piloti.
- [x] Incrementare automaticamente l'esperienza totale dopo ogni gara o torneo.
- [x] Incrementare automaticamente l'esperienza specifica di una pista dopo ogni corsa..
- [x] Fare in modo che l'esperienza acquisita influisca sulle prestazioni delle macchine utilizzate dal pilota.
- [ ] aggiungere alla SmartList e al dettaglio la Scuderia: se si modifica la scuderia di un pilota che guida una macchina, alla macchina viene tolto il pilota che la guida

## Scuderie
- [ ] evitare che si possano inserire piloti o Macchine appartenenti ad altre Scuderie
- [ ] Aggiungere la colonna su SQL delle vittorie Singole
- [ ] Aggiungere la colonna su SQL delle vittorie di Campionato
- [ ] se un pilota appartenente a quella Scuderia vince una gara/campionato la relativa colonna aumenta di 1


## 🏆 Campionati
- [x] Aggiungere una **DropDownList** per ciascun filtro disponibile, migliorando la selezione e la ricerca delle piste.
- [x] Quando creo un campionato le date di partenza di ogni pista devo essere di default quelle dell'inizio della DataInizio del campionato.
- [x] Modificare le frecce della relationalModal in modo che si distinguano( attraverso un titolo/ simbolo diversi)
- [x] Sistemare il tasto esporta in modo che salvi anche le piste e le macchine che fanno parte dei campionati.
- [x] Mettere una singola extention row con piste e macchine

## 🚘 MacchinePiste
- [x] Aggiungere una **DropDownList** per tutti i filtri necessari.
- [x] Rimuovere i filtri superflui o poco utili.

## 🔗 MacchineCampionati
- [x] Spostare la sezione `MacchineCampionati` all'interno della sezione **Campionati**.
- [x] Integrare in Campionati entrambe le `RelationalModal`:
  - Relazione con le **Piste**.
  - Relazione con le **Macchine**.
- [ ] Implementare un sistema di richiesta di iscrizione ai campionati:
  1. L'utente invia una richiesta di iscrizione a un campionato.
  2. La richiesta viene notificata all'amministratore.
  3. L'amministratore può decidere se **accettare o rifiutare** la richiesta.
  4. L'iscrizione viene confermata solamente dopo l'approvazione dell'amministratore.

---
## 🪵log
- [x] dare dei nomi che abbiano senso:
  - MacchinaPiste -> risultati
  - MacchineCampionati -> IscrizioniCampionati
- [x] togliere i filtri inutili
- [x] mettere le DropDownList nei filtri
- [x] Mettere l'opzione di visualizzare 500, 100 o 1500 record (altrimenti il massimo è 100)
- [ ] All'interno della pagina delle richieste utenti mettere, invece che il taste della modifica, 2 tasti, 1 spunta verde che accetta la richiesta di partecipazione e 1 croce rossa che rifiuta la richiesta.

## 👥 Users

# Login
- [x] aggiungere un sistema di login
- [x] mettere DropDownList ai filtri delle pagine User 

## Simulazione
- [x] Sistemare la logica della Simulazione
- [ ] Mettere i filtri relativi alla lunghezza (>=, <=) della pista allinterno della SmartForm





