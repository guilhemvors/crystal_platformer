using UnityEngine;
using System.Collections;

public static class Utils {
	
	/// <summary>
	/// Gets the angle in degree between horizontal and vector2 - vector1
	/// </summary>
	/// <returns>The angle in degree.</returns>
	/// <param name="vector1">Vector1.</param>
	/// <param name="vector2">Vector2.</param>
	public static float getAngleInDegreeRelativeToHorizontal(Vector2 vector1, Vector2 vector2)
	{
		Vector2 dir = new Vector2( vector1.x - vector2.x, vector1.y - vector2.y);
		float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
		return angle;
	}
	
	
	/// <summary>
	/// Gets the angle in radian between horizontal and vector2 - vector1
	/// </summary>
	/// <returns>The angle in radian.</returns>
	/// <param name="vector1">Vector1.</param>
	/// <param name="vector2">Vector2.</param>
	public static float getAngleInRadRelativeToHorizontal(Vector2 vector1, Vector2 vector2)
	{
		Vector2 dir = new Vector2( vector1.x - vector2.x, vector1.y - vector2.y);
		float angle = Mathf.Atan2(dir.y, dir.x);
		return angle;
	}
	
	
	public static float signedAngle(Vector2 from, Vector2 to)
	{
		Vector3 referenceForward = new Vector3(from.x, from.y, 0);
			
			// the vector perpendicular to referenceForward (90 degrees clockwise)
			// (used to determine if angle is positive or negative)
		Vector3 referenceRight = Vector3.Cross(Vector3.forward, referenceForward);
			
		// Get the angle in degrees between 0 and 180
		float angle = Vector3.Angle(to, referenceForward);
		
		// Determine if the degree value should be negative.  Here, a positive value
		// from the dot product means that our vector is on the right of the reference vector   
		// whereas a negative value means we're on the left.
		float sign = Mathf.Sign(Vector3.Dot(to, referenceRight));
		
		float finalAngle = sign * angle;
		
		return finalAngle;
	}
	
	/// <summary>
	/// Detects the bottom collision with platform. Note that actually we have set the File > Project settings >
	/// physics2D > detect ray inside collider to false so that we can cast ray from inside colliders and ignore them.
	/// </summary>
	/// <returns><c>true</c>, if bottom collision with platform was detected, <c>false</c> otherwise.</returns>
	/// <param name="rayStartPosition">Ray start position.</param>
	/// <param name="direction">Direction.</param>
	/// <param name="rayLenght">Ray lenght.</param>
	public static bool detectBottomCollisionWithPlatform(Vector2 rayStartPosition, Vector2 direction, float rayLenght)
	{
		// Raycast this shit
		// note that raycast that are cast from inside a collider ignore this collider!
		RaycastHit2D hit = Physics2D.Raycast(rayStartPosition, direction, rayLenght);
		
		// stop moving only if we hit a plaform or the ground
		if (hit.collider &&
		    hit.collider.gameObject.layer == LayerMask.NameToLayer("Platform") && 
		    hit.normal == Vector2.up)
		{
			return true;
		}
		return false;
	}
	
	
}
