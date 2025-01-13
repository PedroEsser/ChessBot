Shader "Hidden/ChessBoardUI"
{
    Properties
    {
        _ChessPiecesTexture("_ChessPiecesTexture", 2D) = "white" {}
        _LightColor ("LightColor", Color) = (1, 1, 1, 1)
        _DarkColor ("DarkColor", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _ChessPiecesTexture;
            uint _PiecePositions[64];
            uint _HighlightedSquares[64];
            uint _LegalMoves[64];
            float4 _LightColor;
            float4 _DarkColor;

            fixed4 frag(v2f i) : SV_Target
            {
                //fixed4 col = tex2D(_MainTex, i.uv);
                float2 pos = i.uv.xy * 8;
                float2 flooredPos = floor(pos);
                int p = int(flooredPos.x + flooredPos.y * 8);
                bool highlighted = _HighlightedSquares[p] == 1;
                bool legalMove = _LegalMoves[p] == 1;
                   
                float4 col = 0;
                pos -= flooredPos;
                if (_PiecePositions[p] != -1) {
                    float2 aux = float2((float)(_PiecePositions[p] % 6) / 6, (float)floor(_PiecePositions[p] / 6) / 2) + float2(pos.x / 6, 0.5 + pos.y / 2);
                    col = tex2D(_ChessPiecesTexture, aux%1);
                }
                if (col.a != 0)
                    return col;
                if((flooredPos.x + flooredPos.y) % 2 == 0)
                    col = _LightColor;
                else
                    col = _DarkColor;

                if (highlighted || (legalMove && length(pos - .5) < .3))
                    col = .4 * col + .3;

                return col;
            }
            ENDCG
        }
    }
}
