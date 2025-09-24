using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BuoyancyTrigger : MonoBehaviour
{
	[Header("Buoyancy")]
	[Tooltip("World-space Y height of the water surface. If left 0, the top of the trigger bounds is used.")]
	public float surfaceLevelY = 0f;
	[Tooltip("Upward force per meter submerged.")]
	public float buoyancyStrength = 15f;
	[Tooltip("Maximum buoyancy force applied per rigidbody.")]
	public float maxBuoyancyForce = 500f;
	[Tooltip("Extra upward push to help reach the surface when deeply submerged.")]
	public float liftAssist = 2f;

	[Header("Water Drag")]
	[Tooltip("Linear drag applied while inside water.")]
	public float waterDrag = 3f;
	[Tooltip("Angular drag applied while inside water.")]
	public float waterAngularDrag = 2f;
	[Tooltip("Dampen horizontal velocity while submerged.")]
	public float horizontalDamping = 0.25f;

	[Header("Options")]
	[Tooltip("If true, surfaceLevelY will be taken from the top of this trigger every frame.")]
	public bool useTriggerTopAsSurface = true;
	[Tooltip("If true, a small bobbing sinus is added near the surface.")]
	public bool addBobbing = true;
	public float bobbingAmplitude = 0.1f;
	public float bobbingFrequency = 2f;

	readonly HashSet<Rigidbody> _inside = new HashSet<Rigidbody>();
	readonly Dictionary<Rigidbody, (float drag, float angularDrag)> _originalDrag = new Dictionary<Rigidbody, (float, float)>();
	Collider _trigger;

	void Awake()
	{
		_trigger = GetComponent<Collider>();
		_trigger.isTrigger = true;
	}

	void OnEnable()
	{
		_inside.Clear();
		_originalDrag.Clear();
	}

	void OnTriggerEnter(Collider other)
	{
		var rb = other.attachedRigidbody;
		if (rb == null) return;
		if (_inside.Add(rb))
		{
			if (!_originalDrag.ContainsKey(rb))
				_originalDrag[rb] = (rb.linearDamping, rb.angularDamping);
			rb.linearDamping = waterDrag;
			rb.angularDamping = waterAngularDrag;
		}
	}

	void OnTriggerExit(Collider other)
	{
		var rb = other.attachedRigidbody;
		if (rb == null) return;
		_inside.Remove(rb);
		if (_originalDrag.TryGetValue(rb, out var d))
		{
			rb.linearDamping = d.drag;
			rb.angularDamping = d.angularDrag;
			_originalDrag.Remove(rb);
		}
	}

	void FixedUpdate()
	{
		if (useTriggerTopAsSurface && _trigger != null)
		{
			var bounds = _trigger.bounds;
			surfaceLevelY = bounds.max.y;
		}

		foreach (var rb in _inside)
		{
			if (rb == null) continue;
			if (rb.isKinematic) continue;
			Vector3 com = rb.worldCenterOfMass;
			float depth = surfaceLevelY - com.y; // positive when below surface
			if (depth <= 0f) continue;

			float dt = Time.fixedDeltaTime;
			// Buoyancy proportional to depth
			float forceMag = Mathf.Min(buoyancyStrength * depth + liftAssist, maxBuoyancyForce);
			Vector3 force = Vector3.up * forceMag;

			// Optional bobbing near surface
			if (addBobbing)
			{
				float nearSurface = Mathf.Clamp01(1f - Mathf.Abs(depth) * 0.5f);
				force += Vector3.up * (Mathf.Sin(Time.time * bobbingFrequency) * bobbingAmplitude * nearSurface);
			}

			// Apply horizontal damping while submerged
			if (horizontalDamping > 0f)
			{
				Vector3 v = rb.linearVelocity;
				v.x *= 1f - horizontalDamping * dt;
				v.z *= 1f - horizontalDamping * dt;
				rb.linearVelocity = v;
			}

			rb.AddForceAtPosition(force, com, ForceMode.Acceleration);
		}
	}

	void OnDrawGizmosSelected()
	{
		if (_trigger == null) _trigger = GetComponent<Collider>();
		if (_trigger == null) return;

		if (useTriggerTopAsSurface)
		{
			Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
			var b = _trigger.bounds;
			Vector3 a = new Vector3(b.min.x, b.max.y, b.min.z);
			Vector3 c = new Vector3(b.max.x, b.max.y, b.max.z);
			Gizmos.DrawCube((a + c) * 0.5f, new Vector3(b.size.x, 0.02f, b.size.z));
		}
		else
		{
			Gizmos.color = new Color(0f, 0.5f, 1f, 0.3f);
			Gizmos.DrawCube(new Vector3(transform.position.x, surfaceLevelY, transform.position.z), new Vector3(1f, 0.02f, 1f));
		}
	}
}
