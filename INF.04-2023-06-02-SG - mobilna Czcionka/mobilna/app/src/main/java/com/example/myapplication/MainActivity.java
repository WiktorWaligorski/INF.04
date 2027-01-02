package com.example.myapplication;

import android.os.Bundle;
import android.widget.Button;
import android.widget.SeekBar;
import android.widget.TextView;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

public class MainActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_main);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });

        String[] quotes = {"Dzień dobry", "Good morning", "Buenos dias"};
        int[] arrayIterator = {0};

        TextView quoteText = findViewById(R.id.quoteText);
        Button nextBtn = findViewById(R.id.nextBtn);
        SeekBar fontSizePicker = findViewById(R.id.seekBar);

        quoteText.setText(quotes[arrayIterator[0]]);

        nextBtn.setOnClickListener(v -> {
            arrayIterator[0]++;
            if (arrayIterator[0] > 2){
                arrayIterator[0] = 0;
            }
            quoteText.setText(quotes[arrayIterator[0]]);
        });

        fontSizePicker.setOnSeekBarChangeListener(new SeekBar.OnSeekBarChangeListener() {
            @Override
            public void onProgressChanged(SeekBar seekBar, int progress, boolean fromUser) {
                quoteText.setTextSize(progress);
            }

            @Override
            public void onStartTrackingTouch(SeekBar seekBar) {

            }

            @Override
            public void onStopTrackingTouch(SeekBar seekBar) {

            }
        });

    }
}