# AquaHaven on Google Play

Reviewed 17 December 2026 for Android package `com.cdkgames.aquahaven`, internal release 0.1.43 (143) and the local Settings change. These are suggested answers based on source and build inspection. No device network trace was taken.

| Play Console | Current answer | Reason |
| --- | --- | --- |
| Acceso a la aplicación | No hay partes restringidas | No sign-in, membership, payment or external code. Test invitations only control installation. |
| Anuncios | No, mi aplicación no contiene anuncios | No ads or ad SDK found. |
| Seguridad de los datos — recogida o uso compartido | No | No transmission of reportable user data identified. Leave data types unselected. |
| Creación de cuentas, if shown | La aplicación no permite crear cuentas | The game has no account system. |
| Política de privacidad | https://cdkml.github.io/aquahaven-privacy/ | The new Pause → Settings → Privacy Policy button opens the public page in the browser without player identifiers or query parameters. |

## Evidence

- The signed bundle manifest contains INTERNET, VIBRATE and an app-specific signature permission for receiver handling. A permission alone does not establish data collection. No advertising ID permission appeared.
- CoveGame and TankStore keep progress on the device. PlayerPrefs holds preferences including mode and volume. No account, payment, ad, cloud save or analytics integration was found in the player code or package audit.
- Both projects have blank Unity Cloud project IDs. Unity Analytics and crash reporting are off. The serialized engine diagnostics flag is set, but [Unity 6.3 disables diagnostics for unlinked projects](https://docs.unity.com/en-us/engine/6000.3/manual/unity-editor/editor-settings-reference/comp-manager-group/diagnostics-settings). Check build profile overrides and the effective setting again if linking Unity Cloud.
- The new button uses [Application.OpenURL](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application.OpenURL.html) with a fixed address. The game does not embed the page or send saved data to it.

## Before expanding distribution

Google exempts internal-only testing. Complete [Data safety](https://support.google.com/googleplay/android-developer/answer/10787469?hl=en) before closed testing. Review all distributed versions and SDKs together. Data processed only on the device is excluded.

1. Check the final Android build on a phone. Confirm the policy opens from both modes and returning leaves gameplay paused. The published policy currently names 0.1.43. Review both languages for the next build.
2. Verify outbound traffic during startup, gameplay, backgrounding and resume. Investigate any unexpected device IDs, crash reports, usage events or other transmissions before declaring no collection.
3. Before shipping ads, including optional rewarded videos, change [Anuncios](https://support.google.com/googleplay/android-developer/answer/9859455?hl=en) to Sí. Review the SDK and mediation partners' actual collection, sharing, purposes and consent requirements. Update Data safety and both policy translations before rollout. Repeat the data review for analytics, cloud saves or other networked services.
