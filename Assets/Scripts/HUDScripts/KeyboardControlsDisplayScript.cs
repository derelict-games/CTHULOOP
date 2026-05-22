using UnityEngine;

public class KeyboardControlsDisplayScript : MonoBehaviour
{
    public GameObject BackQuote;
    public GameObject One;
    public GameObject Two;
    public GameObject Three;
    public GameObject Four;
    public GameObject Five;
    public GameObject Six;
    public GameObject Seven;
    public GameObject Eight;
    public GameObject Nine;
    public GameObject Zero;
    public GameObject Minus;
    public GameObject EqualsSign;
    public GameObject Backspace;
    public GameObject Tab;
    public GameObject Q;
    public GameObject W;
    public GameObject E;
    public GameObject R;
    public GameObject T;
    public GameObject Y;
    public GameObject U;
    public GameObject I;
    public GameObject O;
    public GameObject P;
    public GameObject LeftBracket;
    public GameObject RightBracket;
    public GameObject BackSlash;
    public GameObject CapsLock;
    public GameObject A;
    public GameObject S;
    public GameObject D;
    public GameObject F;
    public GameObject G;
    public GameObject H;
    public GameObject J;
    public GameObject K;
    public GameObject L;
    public GameObject Semicolon;
    public GameObject Apostrophe;
    public GameObject Enter;
    public GameObject LeftShift;
    public GameObject Z;
    public GameObject X;
    public GameObject C;
    public GameObject V;
    public GameObject B;
    public GameObject N;
    public GameObject M;
    public GameObject LeftCarrot;
    public GameObject RightCarrot;
    public GameObject QuestionMark;
    public GameObject RightShift;
    public GameObject LeftCtrl;
    public GameObject WinKey;
    public GameObject Fn;
    public GameObject LeftAlt;
    public GameObject Space;
    public GameObject RightCtrl;
    public GameObject RightAlt;
    private GameObject[] Buttons;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        BackQuote = transform.Find("BackQuote").gameObject;
        One = transform.Find("One").gameObject;
        Two = transform.Find("Two").gameObject;
        Three = transform.Find("Three").gameObject;
        Four = transform.Find("Four").gameObject;
        Five = transform.Find("Five").gameObject;
        Six = transform.Find("Six").gameObject;
        Seven = transform.Find("Seven").gameObject;
        Eight = transform.Find("Eight").gameObject;
        Nine = transform.Find("Nine").gameObject;
        Zero = transform.Find("Zero").gameObject;
        Minus = transform.Find("Minus").gameObject;
        EqualsSign = transform.Find("EqualsSign").gameObject;
        Backspace = transform.Find("Backspace").gameObject;
        Tab = transform.Find("Tab").gameObject;
        Q = transform.Find("Q").gameObject;
        W = transform.Find("W").gameObject;
        E = transform.Find("E").gameObject;
        R = transform.Find("R").gameObject;
        T = transform.Find("T").gameObject;
        Y = transform.Find("Y").gameObject;
        U = transform.Find("U").gameObject;
        I = transform.Find("I").gameObject;
        O = transform.Find("O").gameObject;
        P = transform.Find("P").gameObject;
        LeftBracket = transform.Find("LeftBracket").gameObject;
        RightBracket = transform.Find("RightBracket").gameObject;
        BackSlash = transform.Find("BackSlash").gameObject;
        CapsLock = transform.Find("CapsLock").gameObject;
        A = transform.Find("A").gameObject;
        S = transform.Find("S").gameObject;
        D = transform.Find("D").gameObject;
        F = transform.Find("F").gameObject;
        G = transform.Find("G").gameObject;
        H = transform.Find("H").gameObject;
        J = transform.Find("J").gameObject;
        K = transform.Find("K").gameObject;
        L = transform.Find("L").gameObject;
        Semicolon = transform.Find("Semicolon").gameObject;
        Apostrophe = transform.Find("Apostrophe").gameObject;
        Enter = transform.Find("Enter").gameObject;
        LeftShift = transform.Find("LeftShift").gameObject;
        Z = transform.Find("Z").gameObject;
        X = transform.Find("X").gameObject;
        C = transform.Find("C").gameObject;
        V = transform.Find("V").gameObject;
        B = transform.Find("B").gameObject;
        N = transform.Find("N").gameObject;
        M = transform.Find("M").gameObject;
        LeftCarrot = transform.Find("LeftCarrot").gameObject;
        RightCarrot = transform.Find("RightCarrot").gameObject;
        QuestionMark = transform.Find("QuestionMark").gameObject;
        RightShift = transform.Find("RightShift").gameObject;
        LeftCtrl = transform.Find("LeftCtrl").gameObject;
        WinKey = transform.Find("WinKey").gameObject;
        Fn = transform.Find("Fn").gameObject;
        LeftAlt = transform.Find("LeftAlt").gameObject;
        Space = transform.Find("Space").gameObject;
        RightCtrl = transform.Find("RightCtrl").gameObject;
        RightAlt = transform.Find("RightAlt").gameObject;
    }
    void Start()
    {
        Buttons = new GameObject[60];
        Buttons[0] = BackQuote;
        Buttons[1] = One;
        Buttons[2] = Two;
        Buttons[3] = Three;
        Buttons[4] = Four;
        Buttons[5] = Five;
        Buttons[6] = Six;
        Buttons[7] = Seven;
        Buttons[8] = Eight;
        Buttons[9] = Nine;
        Buttons[10] = Zero;
        Buttons[11] = Minus;
        Buttons[12] = EqualsSign;
        Buttons[13] = Backspace;
        Buttons[14] = Tab;
        Buttons[15] = Q;
        Buttons[16] = W;
        Buttons[17] = E;
        Buttons[18] = R;
        Buttons[19] = T;
        Buttons[20] = Y;
        Buttons[21] = U;
        Buttons[22] = I;
        Buttons[23] = O;
        Buttons[24] = P;
        Buttons[25] = LeftBracket;
        Buttons[26] = RightBracket;
        Buttons[27] = BackSlash;
        Buttons[28] = CapsLock;
        Buttons[29] = A;
        Buttons[30] = S;
        Buttons[31] = D;
        Buttons[32] = F;
        Buttons[33] = G;
        Buttons[34] = H;
        Buttons[35] = J;
        Buttons[36] = K;
        Buttons[37] = L;
        Buttons[38] = Semicolon;
        Buttons[39] = Apostrophe;
        Buttons[40] = Enter;
        Buttons[41] = LeftShift;
        Buttons[42] = Z;
        Buttons[43] = X;
        Buttons[44] = C;
        Buttons[45] = V;
        Buttons[46] = B;
        Buttons[47] = N;
        Buttons[48] = M;
        Buttons[49] = LeftCarrot;
        Buttons[50] = RightCarrot;
        Buttons[51] = QuestionMark;
        Buttons[52] = RightShift;
        Buttons[53] = LeftCtrl;
        Buttons[54] = WinKey;
        Buttons[55] = Fn;
        Buttons[56] = LeftAlt;
        Buttons[57] = Space;
        Buttons[58] = RightCtrl;
        Buttons[59] = RightAlt;
        HideAllButtons();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        ButtonInput(Input.GetKey(KeyCode.BackQuote), BackQuote);
        ButtonInput(Input.GetKey(KeyCode.Alpha1), One);
        ButtonInput(Input.GetKey(KeyCode.Alpha2), Two);
        ButtonInput(Input.GetKey(KeyCode.Alpha3), Three);
        ButtonInput(Input.GetKey(KeyCode.Alpha4), Four);
        ButtonInput(Input.GetKey(KeyCode.Alpha5), Five);
        ButtonInput(Input.GetKey(KeyCode.Alpha6), Six);
        ButtonInput(Input.GetKey(KeyCode.Alpha7), Seven);
        ButtonInput(Input.GetKey(KeyCode.Alpha8), Eight);
        ButtonInput(Input.GetKey(KeyCode.Alpha9), Nine);
        ButtonInput(Input.GetKey(KeyCode.Alpha0), Zero);
        ButtonInput(Input.GetKey(KeyCode.Minus), Minus);
        ButtonInput(Input.GetKey(KeyCode.Equals), EqualsSign); ;
        ButtonInput(Input.GetKey(KeyCode.Backspace), Backspace);
        ButtonInput(Input.GetKey(KeyCode.Tab), Tab);
        ButtonInput(Input.GetKey(KeyCode.Q), Q);
        ButtonInput(Input.GetKey(KeyCode.W), W);
        ButtonInput(Input.GetKey(KeyCode.E), E);
        ButtonInput(Input.GetKey(KeyCode.R), R);
        ButtonInput(Input.GetKey(KeyCode.T), T);
        ButtonInput(Input.GetKey(KeyCode.Y), Y);
        ButtonInput(Input.GetKey(KeyCode.U), U);
        ButtonInput(Input.GetKey(KeyCode.I), I);
        ButtonInput(Input.GetKey(KeyCode.O), O);
        ButtonInput(Input.GetKey(KeyCode.P), P);
        ButtonInput(Input.GetKey(KeyCode.LeftBracket), LeftBracket);
        ButtonInput(Input.GetKey(KeyCode.RightBracket), RightBracket);
        ButtonInput(Input.GetKey(KeyCode.Backslash), BackSlash);
        ButtonInput(Input.GetKey(KeyCode.CapsLock), CapsLock);
        ButtonInput(Input.GetKey(KeyCode.A), A);
        ButtonInput(Input.GetKey(KeyCode.S), S);
        ButtonInput(Input.GetKey(KeyCode.D), D);
        ButtonInput(Input.GetKey(KeyCode.F), F);
        ButtonInput(Input.GetKey(KeyCode.G), G);
        ButtonInput(Input.GetKey(KeyCode.H), H);
        ButtonInput(Input.GetKey(KeyCode.J), J);
        ButtonInput(Input.GetKey(KeyCode.K), K);
        ButtonInput(Input.GetKey(KeyCode.L), L);
        ButtonInput(Input.GetKey(KeyCode.Semicolon), Semicolon);
        ButtonInput(Input.GetKey(KeyCode.Quote), Apostrophe);
        ButtonInput(Input.GetKey(KeyCode.Return), Enter);
        ButtonInput(Input.GetKey(KeyCode.LeftShift), LeftShift);
        ButtonInput(Input.GetKey(KeyCode.Z), Z);
        ButtonInput(Input.GetKey(KeyCode.X), X);
        ButtonInput(Input.GetKey(KeyCode.C), C);
        ButtonInput(Input.GetKey(KeyCode.V), V);
        ButtonInput(Input.GetKey(KeyCode.B), B);
        ButtonInput(Input.GetKey(KeyCode.N), N);
        ButtonInput(Input.GetKey(KeyCode.M), M);
        ButtonInput(Input.GetKey(KeyCode.Comma), LeftCarrot);
        ButtonInput(Input.GetKey(KeyCode.Period), RightCarrot);
        ButtonInput(Input.GetKey(KeyCode.Slash), QuestionMark);
        ButtonInput(Input.GetKey(KeyCode.RightShift), RightShift);
        ButtonInput(Input.GetKey(KeyCode.LeftControl), LeftCtrl);
        ButtonInput(Input.GetKey(KeyCode.LeftWindows), WinKey);
        ButtonInput(Input.GetKey(KeyCode.RightWindows), Fn);
        ButtonInput(Input.GetKey(KeyCode.LeftAlt), LeftAlt);
        ButtonInput(Input.GetKey(KeyCode.Space), Space);
        ButtonInput(Input.GetKey(KeyCode.RightControl), RightCtrl);
        ButtonInput(Input.GetKey(KeyCode.RightAlt), RightAlt);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void ButtonInput(bool b, GameObject button)
    {
        if (b) ShowButton(button);
        else HideButton(button);
    }

    void ShowButton(GameObject buttonObject)
    {
        buttonObject.SetActive(true);
    }

    void HideButton(GameObject buttonObject)
    {
        buttonObject.SetActive(false);
    }

    void HideAllButtons()
    {
        foreach (GameObject button in Buttons) HideButton(button);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void DebugLog(string s)
    {
        Debug.Log("'" + s + "' is pressed");
    }
}