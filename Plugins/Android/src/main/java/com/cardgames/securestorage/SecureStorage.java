
using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

package com.cardgames.securestorage;

import android.security.keystore.KeyGenParameterSpec;
import android.security.keystore.KeyProperties;

import java.nio.charset.StandardCharsets;
import java.security.KeyStore;
import java.util.Arrays;

import javax.crypto.Cipher;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.spec.GCMParameterSpec;

public class SecureStorage
{

    private static final String KEY_ALIAS = "CardGames_Secure_Coin_Key";
    private static final String ANDROID_KEYSTORE = "AndroidKeyStore";
    private static final String TRANSFORMATION = "AES/GCM/NoPadding";

    private static SecretKey getOrCreateKey() throws Exception
    {

        KeyStore keyStore = KeyStore.getInstance(ANDROID_KEYSTORE);
        keyStore.load(null);

        if (keyStore.containsAlias(KEY_ALIAS)) {
            return ((KeyStore.SecretKeyEntry)
                    keyStore.getEntry(KEY_ALIAS, null)).getSecretKey();
}

KeyGenerator keyGenerator = KeyGenerator.getInstance(
        KeyProperties.KEY_ALGORITHM_AES,
        ANDROID_KEYSTORE
);

KeyGenParameterSpec spec = new KeyGenParameterSpec.Builder(
        KEY_ALIAS,
        KeyProperties.PURPOSE_ENCRYPT |
        KeyProperties.PURPOSE_DECRYPT
)
        .setBlockModes(KeyProperties.BLOCK_MODE_GCM)
        .setEncryptionPaddings(
                KeyProperties.ENCRYPTION_PADDING_NONE
        )
        .setKeySize(256)
        .build();

keyGenerator.init(spec);

return keyGenerator.generateKey();
    }

    public static String encrypt(String plainText) throws Exception
{

    SecretKey key = getOrCreateKey();

    Cipher cipher = Cipher.getInstance(TRANSFORMATION);
    cipher.init(Cipher.ENCRYPT_MODE, key);

    byte[] encrypted = cipher.doFinal(
            plainText.getBytes(StandardCharsets.UTF_8)
    );

    byte[] iv = cipher.getIV();

    byte[] combined = new byte[iv.length + encrypted.length];

    System.arraycopy(iv, 0, combined, 0, iv.length);
    System.arraycopy(
            encrypted, 0,
            combined, iv.length,
            encrypted.length
    );

    return android.util.Base64.encodeToString(
            combined,
            android.util.Base64.NO_WRAP
    );
    }

    public static String decrypt(String encryptedText) throws Exception
{

        byte[]
    combined = android.util.Base64.decode(
                encryptedText,
                android.util.Base64.NO_WRAP
        );

        if (combined.length <= 12) {
        throw new IllegalArgumentException("Invalid encrypted data");
    }

        byte[]
    iv = Arrays.copyOfRange(combined, 0, 12);

        byte[]
    encrypted = Arrays.copyOfRange(
                combined, 12, combined.length
        );

    SecretKey key = getOrCreateKey();

    Cipher cipher = Cipher.getInstance(TRANSFORMATION);

    GCMParameterSpec spec = new GCMParameterSpec(128, iv);

cipher.init(Cipher.DECRYPT_MODE, key, spec);

byte[] decrypted = cipher.doFinal(encrypted);

return new String(decrypted, StandardCharsets.UTF_8);
    }
}
