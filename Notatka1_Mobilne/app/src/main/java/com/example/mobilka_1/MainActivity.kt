package com.example.mobilka_1

import android.os.Bundle
import android.view.View
import android.widget.ArrayAdapter
import android.widget.Button
import android.widget.EditText
import android.widget.ListView
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity

// Dopasuj nazwę pakietu do swojego projektu

class MainActivity : AppCompatActivity() {
    private var etNoteInput: EditText? = null
    private var btnAddNote: Button? = null
    private var lvNotes: ListView? = null

    // Lista przechowująca treść notatek
    private var notesList: ArrayList<String?>? = null

    // Adapter łączący listę danych z widokiem ListView
    private var adapter: ArrayAdapter<String?>? = null

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        // Inicjalizacja komponentów interfejsu
        etNoteInput = findViewById<EditText?>(R.id.etNoteInput)
        btnAddNote = findViewById<Button?>(R.id.btnAddNote)
        lvNotes = findViewById<ListView?>(R.id.lvNotes)

        // 1. Stan początkowy: Tworzenie listy i dodanie 3 początkowych notatek
        val list = ArrayList<String?>()
        list.add("Zakupy: chleb, masło, ser")
        list.add("do zrobienia: obiad")
        list.add("weekend kino")
        notesList = list

        // Konfiguracja adaptera (używamy domyślnego układu android.R.layout.simple_list_item_1)
        adapter = ArrayAdapter<String?>(this, android.R.layout.simple_list_item_1, notesList!!)
        lvNotes!!.setAdapter(adapter)

        // 2. Obsługa kliknięcia przycisku - dodawanie nowej notatki
        btnAddNote!!.setOnClickListener(object : View.OnClickListener {
            override fun onClick(v: View?) {
                val newNoteText = etNoteInput!!.getText().toString().trim { it <= ' ' }

                // Sprawdzenie, czy użytkownik wpisał jakikolwiek tekst
                if (!newNoteText.isEmpty()) {
                    // Dodanie elementu na koniec listy (automatycznie jako ostatni element)
                    notesList!!.add(newNoteText)


                    // Powiadomienie adaptera o zmianie danych w celu odświeżenia widoku
                    adapter!!.notifyDataSetChanged()


                    // Czyszczenie pola edycyjnego po dodaniu
                    etNoteInput!!.setText("")
                } else {
                    Toast.makeText(
                        this@MainActivity,
                        "Pole nie może być puste!",
                        Toast.LENGTH_SHORT
                    ).show()
                }
            }
        })
    }
}