namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 English lessons. Each is the picture shown when a lesson's working
/// model (wwwroot/js/models/y3-english.js) is unavailable.
/// </summary>
public static class Year3EnglishDiagrams
{
    public const string WordClasses = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A sentence with each word labelled by its word class">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Every word has a job</text>
          <g text-anchor="middle" font-size="13" font-weight="700">
            <text x="24" y="60" fill="#64748B" font-weight="500">The</text>
            <rect x="44" y="40" width="62" height="30" rx="8" fill="#FEF3C7" stroke="#D97706"/><text x="75" y="60" fill="#B45309">hungry</text>
            <rect x="112" y="40" width="40" height="30" rx="8" fill="#DBEAFE" stroke="#2563EB"/><text x="132" y="60" fill="#1D4ED8">fox</text>
            <rect x="158" y="40" width="40" height="30" rx="8" fill="#CCFBF1" stroke="#0D9488"/><text x="178" y="60" fill="#0F766E">ran</text>
            <rect x="204" y="40" width="66" height="30" rx="8" fill="#EDE9FE" stroke="#7C3AED"/><text x="237" y="60" fill="#6D28D9">quickly</text>
            <rect x="276" y="40" width="56" height="30" rx="8" fill="#ECFDF5" stroke="#059669"/><text x="304" y="60" fill="#047857">under</text>
            <text x="347" y="60" fill="#64748B" font-weight="500">the</text>
            <text x="376" y="60" fill="#1D4ED8">gate.</text>
          </g>
          <g font-size="11.5" font-weight="700">
            <rect x="20" y="88" width="360" height="20" rx="5" fill="#DBEAFE"/><text x="30" y="102" fill="#1D4ED8">Noun: names a thing (fox, gate)</text>
            <rect x="20" y="110" width="360" height="20" rx="5" fill="#CCFBF1"/><text x="30" y="124" fill="#0F766E">Verb: a doing word (ran)</text>
            <rect x="20" y="132" width="360" height="20" rx="5" fill="#FEF3C7"/><text x="30" y="146" fill="#B45309">Adjective: describes a noun (hungry)</text>
            <rect x="20" y="154" width="360" height="20" rx="5" fill="#EDE9FE"/><text x="30" y="168" fill="#6D28D9">Adverb: says how it is done (quickly)</text>
            <rect x="20" y="176" width="360" height="20" rx="5" fill="#ECFDF5"/><text x="30" y="190" fill="#047857">Preposition: says where (under)</text>
          </g>
        </svg>
        """;

    public const string SpeechMarksAndJoiners = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Inverted commas around spoken words, and a joining word linking two ideas">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Inverted commas hug the spoken words</text>
          <circle cx="46" cy="66" r="22" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <circle cx="39" cy="61" r="2.5" fill="#0F172A"/><circle cx="53" cy="61" r="2.5" fill="#0F172A"/>
          <path d="M38 72 Q46 80 54 72" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round"/>
          <path d="M92 42 H250 a8 8 0 0 1 8 8 V82 a8 8 0 0 1 -8 8 H92 a8 8 0 0 1 -8 -8 V72 L70 66 L84 60 V50 a8 8 0 0 1 8 -8 Z" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1.5"/>
          <text x="171" y="71" text-anchor="middle" fill="#0F172A" font-size="14" font-weight="700">Come inside</text>
          <text x="46" y="104" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">Mum</text>
          <rect x="60" y="112" width="280" height="30" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="200" y="132" text-anchor="middle" fill="#1D4ED8" font-size="14" font-weight="700">“Come inside,” called Mum.</text>
          <text x="200" y="162" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">A joining word links two ideas</text>
          <rect x="20" y="170" width="360" height="26" rx="8" fill="#CCFBF1" stroke="#0D9488"/>
          <text x="200" y="188" text-anchor="middle" fill="#0F766E" font-size="13" font-weight="700">I wore my coat because it was cold.</text>
        </svg>
        """;

    public const string ClueDetective = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Retrieval finds the answer in the words; inference adds a clue to the things you know">
          <rect x="16" y="10" width="368" height="34" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="200" y="32" text-anchor="middle" fill="#0F172A" font-size="13" font-weight="700">Jack grabbed his big blue umbrella.</text>
          <rect x="16" y="56" width="178" height="62" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="105" y="74" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">Find it (retrieval)</text>
          <text x="105" y="92" text-anchor="middle" fill="#0F172A" font-size="11">What colour is it?</text>
          <text x="105" y="109" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">Blue. It says so!</text>
          <rect x="206" y="56" width="178" height="62" rx="8" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="295" y="74" text-anchor="middle" fill="#6D28D9" font-size="11" font-weight="700">Work it out (inference)</text>
          <text x="295" y="92" text-anchor="middle" fill="#0F172A" font-size="11">What is the weather like?</text>
          <text x="295" y="109" text-anchor="middle" fill="#6D28D9" font-size="12" font-weight="700">Rainy. I worked it out!</text>
          <g text-anchor="middle" font-size="11.5" font-weight="700">
            <rect x="16" y="140" width="104" height="44" rx="8" fill="#FEF3C7" stroke="#D97706"/>
            <text x="68" y="158" fill="#B45309">Text clue</text><text x="68" y="174" fill="#0F172A" font-size="11">an umbrella</text>
            <text x="134" y="168" fill="#0F172A" font-size="18">+</text>
            <rect x="148" y="140" width="104" height="44" rx="8" fill="#CCFBF1" stroke="#0D9488"/>
            <text x="200" y="158" fill="#0F766E">Things I know</text><text x="200" y="174" fill="#0F172A" font-size="11">used in the rain</text>
            <text x="266" y="168" fill="#0F172A" font-size="18">=</text>
            <rect x="280" y="140" width="104" height="44" rx="8" fill="#ECFDF5" stroke="#059669"/>
            <text x="332" y="158" fill="#047857">Inference</text><text x="332" y="174" fill="#0F172A" font-size="11">it is raining</text>
          </g>
        </svg>
        """;
}
