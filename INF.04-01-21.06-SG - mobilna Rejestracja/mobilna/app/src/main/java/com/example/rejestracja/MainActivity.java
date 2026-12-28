package com.example.rejestracja;

import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import org.w3c.dom.Text;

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

        Button confirmBtn = findViewById(R.id.confirmBtn);

        EditText mailInput = findViewById(R.id.mailInput);

        EditText passwordInput = findViewById(R.id.passwordInput);

        EditText passwordInputRepeated = findViewById(R.id.passwordInputRepeat);

        TextView response = findViewById(R.id.response);

        confirmBtn.setOnClickListener(v -> {
            String mailString = mailInput.getText().toString();
            String passwordString = passwordInput.getText().toString();
            String passwordRep = passwordInputRepeated.getText().toString();

            if (!mailString.contains("@")){
                response.setText("Nieprawidłowy adres e-mail");
            } else if (!passwordString.equals(passwordRep)) {
                response.setText("Hasła się różnią");
            }
            else{
                response.setText("Witaj " + mailString);
            }
        });
    }
}