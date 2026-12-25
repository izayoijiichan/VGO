// ----------------------------------------------------------------------
// @Namespace : UniVgo2
// @Class     : UnityExtensions
// ----------------------------------------------------------------------
#nullable enable
namespace UniVgo2
{
    using UnityEngine;

    /// <summary>
    /// Unity Extensions
    /// </summary>
    public static class UnityExtensions
    {
        /// <summary>
        /// Convert Color to float[3].
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static float[] ToArray3(this in UnityEngine.Color c)
        {
            return new float[3] { c.r, c.g, c.b };
        }

        /// <summary>
        /// Convert Color to float[4].
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static float[] ToArray4(this in UnityEngine.Color c)
        {
            return new float[4] { c.r, c.g, c.b, c.a };
        }

        /// <summary>
        /// Convert Quaternion to float[4].
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        public static float[] ToArray(this in Quaternion q)
        {
            return new float[] { q.x, q.y, q.z, q.w };
        }

        /// <summary>
        /// Convert Vector2 to float[2].
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static float[] ToArray(this in Vector2 v)
        {
            return new float[] { v.x, v.y };
        }

        /// <summary>
        /// Convert Vector3 to float[3].
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static float[] ToArray(this in Vector3 v)
        {
            return new float[] { v.x, v.y, v.z };
        }

        /// <summary>
        /// Convert Vector4 to float[4].
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static float[] ToArray(this in Vector4 v)
        {
            return new float[] { v.x, v.y, v.z, v.w };
        }

        /// <summary>
        /// Convert Vector4 to float[2].
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static float[] ToArray2(this in Vector4 v)
        {
            return new float[] { v.x, v.y };
        }

        /// <summary>
        /// Convert Vector4 to float[3].
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static float[] ToArray3(this in Vector4 v)
        {
            return new float[] { v.x, v.y, v.z };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static Vector2 ReverseUV(this in Vector2 v)
        {
            return new Vector2(v.x, 1.0f - v.y);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static Vector3 ReverseZ(this in Vector3 v)
        {
            return new Vector3(v.x, v.y, -v.z);
        }

        /// <summary>
        /// Reflect Euler rotation angles across the Z axis.
        /// </summary>
        public static Vector3 ReverseEulerZ(this in Vector3 angles)
        {
            return new Vector3(-angles.x, -angles.y, angles.z);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public static Vector4 ReverseZ(this in Vector4 v)
        {
            return new Vector4(v.x, v.y, -v.z, v.w);
        }

        /// <summary>
        /// Convert a tangent to the opposite handedness coordinate system.
        /// </summary>
        /// <param name="v">The tangent.</param>
        /// <returns>The converted tangent.</returns>
        public static Vector4 ReverseTangent(this in Vector4 v)
        {
            return new Vector4(v.x, v.y, -v.z, -v.w);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        public static Quaternion ReverseZ(this in Quaternion q)
        {
            q.ToAngleAxis(out float angle, out Vector3 axis);

            return Quaternion.AngleAxis(-angle, ReverseZ(axis));
        }

        /// <summary>
        /// Reflect a matrix across the Z axis without decomposing it.
        /// </summary>
        /// <param name="m">The matrix to convert.</param>
        /// <returns>The converted matrix.</returns>
        public static Matrix4x4 ReverseZ(this in Matrix4x4 m)
        {
            var result = m;

            result.m02 = -result.m02;
            result.m12 = -result.m12;
            result.m20 = -result.m20;
            result.m21 = -result.m21;
            result.m23 = -result.m23;
            result.m32 = -result.m32;

            return result;
        }

        /// <summary>
        /// Extract the translation from the matrix.
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns>translation</returns>
        public static Vector3 ExtractTranslation(this in Matrix4x4 matrix)
        {
            Vector3 translation;

            translation.x = matrix.m03;
            translation.y = matrix.m13;
            translation.z = matrix.m23;

            return translation;
        }

        /// <summary>
        /// Extract the rotation from the matrix.
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns>rotation</returns>
        /// <remarks>
        /// https://forum.unity.com/threads/how-to-assign-matrix4x4-to-transform.121966/
        /// </remarks>
        public static Quaternion ExtractRotation(this in Matrix4x4 matrix)
        {
            Vector3 forward;

            forward.x = matrix.m02;
            forward.y = matrix.m12;
            forward.z = matrix.m22;

            Vector3 upwards;

            upwards.x = matrix.m01;
            upwards.y = matrix.m11;
            upwards.z = matrix.m21;

            return Quaternion.LookRotation(forward, upwards);
        }

        /// <summary>
        /// Extract the scale from the matrix.
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns>scale</returns>
        public static Vector3 ExtractScale(this in Matrix4x4 matrix)
        {
            Vector3 scale;

            scale.x = new Vector4(matrix.m00, matrix.m10, matrix.m20, matrix.m30).magnitude;
            scale.y = new Vector4(matrix.m01, matrix.m11, matrix.m21, matrix.m31).magnitude;
            scale.z = new Vector4(matrix.m02, matrix.m12, matrix.m22, matrix.m32).magnitude;

            return scale;
        }
    }
}
