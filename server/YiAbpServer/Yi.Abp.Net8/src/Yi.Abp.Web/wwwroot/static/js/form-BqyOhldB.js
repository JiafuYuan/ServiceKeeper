var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as Se, q as C, v as R, r as _, o as d, h as D, i as r, f as s, b as l, g as m, U as k, V as y, c as v, S as ee, Q as T, R as A, aQ as Ee, T as Te, aA as $, a1 as Pe, a2 as De, _ as Ne, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { _ as Ue, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-_vzUnGHL.js";
import { _ as Re, __tla as __tla_2 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-BQa_TYPP.js";
import { l as Ae, D as $e, __tla as __tla_3 } from "./service-D51CG3Ye.js";
import { __tla as __tla_4 } from "./config-DFZwm2OB.js";
let Rt;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let g, Ie, Me, He, Le, ze, Oe, Fe, Be, We, Ke, qe, Ze, Xe, Ge, je, Qe, Ye, Je, et, tt, lt, at, rt, ot, nt, st, ut, it, dt, pt, ct, mt, vt, ft, ht, _t, gt, bt, yt, Vt, xt, kt, wt, Ct, St, Et;
  g = (I) => (Pe("data-v-54447daa"), I = I(), De(), I);
  Ie = {
    class: "form-section"
  };
  Me = g(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "\u57FA\u7840\u4FE1\u606F"),
    s("span", {
      class: "section-sub"
    }, "\u9009\u62E9\u6258\u7BA1\u6A21\u5F0F\u4E0E\u57FA\u7840\u6807\u8BC6")
  ], -1));
  He = {
    class: "text-xs text-gray-400 ml-3"
  };
  Le = {
    class: "inline-flex items-center gap-1"
  };
  ze = g(() => s("span", null, "\u670D\u52A1\u540D", -1));
  Oe = g(() => s("span", {
    class: "help-dot"
  }, "?", -1));
  Fe = {
    class: "form-section"
  };
  Be = {
    class: "section-header"
  };
  We = {
    class: "section-title"
  };
  Ke = {
    class: "section-sub"
  };
  qe = {
    class: "w-full flex flex-col gap-2"
  };
  Ze = {
    class: "flex gap-2"
  };
  Xe = {
    key: 0,
    class: "rounded border border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/60 p-2.5 text-xs flex flex-col gap-2"
  };
  Ge = {
    key: 0,
    class: "flex flex-col gap-1.5 max-h-[168px] overflow-auto"
  };
  je = [
    "onClick"
  ];
  Qe = {
    class: "min-w-0 flex-1"
  };
  Ye = {
    class: "flex flex-wrap items-center gap-1.5"
  };
  Je = {
    class: "font-mono font-medium truncate"
  };
  et = {
    key: 1,
    class: "font-mono text-blue-600 dark:text-blue-400 truncate"
  };
  tt = {
    class: "text-[11px] text-gray-400 mt-0.5 truncate"
  };
  lt = g(() => s("div", {
    class: "text-xs text-gray-400 pl-[108px] -mt-2"
  }, [
    m(" \u7559\u7A7A\u65F6\u81EA\u52A8\u843D\u76D8\u5230 "),
    s("code", {
      class: "font-mono"
    }, "<\u5DE5\u4F5C\u76EE\u5F55>\\logs\\stdout.log"),
    m(" \u4E0E "),
    s("code", {
      class: "font-mono"
    }, "stderr.log"),
    m("\uFF08\u9ED8\u8BA4\u5F00\u542F 10MB \u8F6E\u8F6C\uFF09\u3002 ")
  ], -1));
  at = {
    class: "form-section mb-0"
  };
  rt = g(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "\u5347\u7EA7\u4FDD\u62A4\u4E0E\u8FD0\u884C\u7B56\u7565"),
    s("span", {
      class: "section-sub"
    }, "\u4FDD\u62A4\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\uFF08\u5982 .pfx \u8BC1\u4E66\u3001\u914D\u7F6E\u4E0E\u6570\u636E\u76EE\u5F55\uFF09\u4E0D\u88AB\u66FF\u6362\u6216\u5220\u9664")
  ], -1));
  ot = {
    class: "w-full"
  };
  nt = {
    class: "flex flex-wrap items-center gap-2 mb-2"
  };
  st = {
    class: "flex flex-wrap gap-1.5 mb-2 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40 min-h-[36px] items-center"
  };
  ut = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  it = {
    class: "flex gap-2"
  };
  dt = {
    class: "inline-flex items-center gap-1"
  };
  pt = g(() => s("span", null, "\u4FDD\u7559\u5907\u4EFD\u4E0A\u9650", -1));
  ct = g(() => s("span", {
    class: "help-dot"
  }, "?", -1));
  mt = g(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "\u5E94\u7528\u7EA7\u5065\u5EB7\u68C0\u67E5"),
    s("span", {
      class: "section-sub"
    }, " \u5347\u7EA7\u89C2\u5BDF\u671F\u4E0E\u8FD0\u884C\u76D1\u63A7\u5C06\u989D\u5916\u63A2\u6D4B HTTP \u63A5\u53E3\u6216 TCP \u7AEF\u53E3\uFF0C\u672A\u901A\u8FC7\u5C06\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
  ], -1));
  vt = {
    key: 0,
    class: "form-section mb-0"
  };
  ft = g(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "NSSM \u9AD8\u7EA7\u8FD0\u884C\u53C2\u6570"),
    s("span", {
      class: "section-sub"
    }, " \u5B89\u88C5\u65F6\u81EA\u52A8\u5199\u5165 NSSM\uFF1B\u5DF2\u5B89\u88C5\u670D\u52A1\u4FEE\u6539\u540E\u8BF7\u5728\u5217\u8868\u6267\u884C\u300C\u540C\u6B65 NSSM \u914D\u7F6E\u300D\u5E76\u91CD\u542F\u751F\u6548 ")
  ], -1));
  ht = {
    class: "inline-flex items-center gap-1"
  };
  _t = g(() => s("span", null, "\u91CD\u542F\u5EF6\u8FDF(ms)", -1));
  gt = g(() => s("span", {
    class: "help-dot"
  }, "?", -1));
  bt = {
    class: "inline-flex items-center gap-1"
  };
  yt = g(() => s("span", null, "\u5F02\u5E38\u8282\u6D41(\u79D2)", -1));
  Vt = g(() => s("span", {
    class: "help-dot"
  }, "?", -1));
  xt = {
    class: "w-full"
  };
  kt = {
    class: "flex flex-wrap items-center gap-2 mb-2"
  };
  wt = {
    key: 0,
    class: "text-xs text-gray-400 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40"
  };
  Ct = {
    key: 1,
    class: "flex flex-col gap-2"
  };
  St = g(() => s("span", {
    class: "text-gray-400 font-mono"
  }, "=", -1));
  Et = Se({
    __name: "form",
    props: {
      formInline: {},
      disableServiceName: {
        type: Boolean
      },
      serviceId: {}
    },
    setup(I, { expose: te }) {
      const O = I, V = C(), t = C(O.formInline), L = C(""), F = C(false), B = C(false), z = C("directory"), f = R(() => t.value.deployMode === "WebDirectory"), P = R(() => {
        var _a;
        return (_a = t.value.healthCheckType) != null ? _a : "None";
      }), W = R(() => P.value !== "None");
      t.value.healthCheckType || (t.value.healthCheckType = "None"), t.value.healthCheckTimeoutSeconds == null && (t.value.healthCheckTimeoutSeconds = 5), t.value.environmentVariables || (t.value.environmentVariables = []), t.value.startMode || (t.value.startMode = "Auto"), t.value.restartDelayMs == null && (t.value.restartDelayMs = 5e3), t.value.throttleSeconds == null && (t.value.throttleSeconds = 15), t.value.exitAction || (t.value.exitAction = "Restart");
      const K = C(false), w = C([]), S = C(""), M = C("info"), le = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/, ae = /^[A-Za-z_][A-Za-z0-9_.-]{0,127}$/, re = /^[A-Za-z]:[\\/]/, oe = /^\\\\[^\\]+\\[^\\]+/, ne = [
        {
          label: "\u81EA\u52A8\u542F\u52A8 (Auto)",
          value: "Auto",
          desc: "SERVICE_AUTO_START"
        },
        {
          label: "\u5EF6\u8FDF\u81EA\u52A8\u542F\u52A8 (DelayedAuto)",
          value: "DelayedAuto",
          desc: "SERVICE_DELAYED_AUTO_START"
        },
        {
          label: "\u624B\u52A8\u542F\u52A8 (Demand)",
          value: "Demand",
          desc: "SERVICE_DEMAND_START"
        },
        {
          label: "\u5DF2\u7981\u7528 (Disabled)",
          value: "Disabled",
          desc: "SERVICE_DISABLED"
        }
      ], se = [
        {
          label: "\u81EA\u52A8\u91CD\u542F (Restart)",
          value: "Restart"
        },
        {
          label: "\u5FFD\u7565\u9000\u51FA (Ignore)",
          value: "Ignore"
        },
        {
          label: "\u6B63\u5E38\u505C\u6B62 (Exit)",
          value: "Exit"
        },
        {
          label: "\u5F3A\u5236\u7EC8\u6B62 (Suicide)",
          value: "Suicide"
        }
      ], ue = [
        {
          key: "ASPNETCORE_ENVIRONMENT",
          value: "Production"
        },
        {
          key: "ASPNETCORE_URLS",
          value: "http://*:5000"
        }
      ];
      function N(n) {
        for (let e = 0; e < n.length; e++) {
          const o = n.charCodeAt(e);
          if (o <= 31 || o === 127) return true;
        }
        return false;
      }
      function q(n, e) {
        return (o, i, u) => {
          const h = i != null ? i : "";
          if (!h.trim()) {
            if (e) {
              u(new Error(`\u8BF7\u8F93\u5165\u6216\u9009\u62E9${n}`));
              return;
            }
            if (N(h)) {
              u(new Error(`${n}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
              return;
            }
            u();
            return;
          }
          if (N(h)) {
            u(new Error(`${n}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
            return;
          }
          if (h.includes('"')) {
            u(new Error(`${n}\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")`));
            return;
          }
          u();
        };
      }
      const ie = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Windows \u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            validator: (n, e, o) => {
              const i = (e != null ? e : "").trim();
              if (!i) {
                o();
                return;
              }
              if (!le.test(i) || i.includes("..")) {
                o(new Error("\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u957F\u5EA6 2~64 \u4F4D\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)"));
                return;
              }
              o();
            },
            trigger: "blur"
          }
        ],
        displayName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u670D\u52A1\u5C55\u793A\u540D\u79F0",
            trigger: "blur"
          }
        ],
        workDirectory: [
          {
            required: true,
            message: "\u8BF7\u9009\u62E9\u6216\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55",
            trigger: "blur"
          },
          {
            validator: (n, e, o) => {
              const i = e != null ? e : "";
              if (!i.trim()) {
                o(new Error("\u8BF7\u9009\u62E9\u6216\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55"));
                return;
              }
              if (N(i)) {
                o(new Error("\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const u = i.trim();
              if (u.includes('"')) {
                o(new Error('\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              if (!re.test(u) && !oe.test(u)) {
                o(new Error("\u5DE5\u4F5C\u76EE\u5F55\u5FC5\u987B\u4E3A Windows \u7EDD\u5BF9\u8DEF\u5F84\uFF08\u4F8B\u5982 D:\\Apps\\MyService\uFF09"));
                return;
              }
              o();
            },
            trigger: "blur"
          }
        ],
        executablePath: [
          {
            validator: (n, e, o) => {
              if (f.value) {
                o();
                return;
              }
              q("\u4E3B\u7A0B\u5E8F\u8DEF\u5F84", true)(n, e, o);
            },
            trigger: "blur"
          }
        ],
        stdoutLogPath: [
          {
            validator: q("\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stderrLogPath: [
          {
            validator: q("\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stopTimeoutSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u505C\u670D\u8D85\u65F6\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 600,
            message: "\u505C\u670D\u8D85\u65F6\u8303\u56F4 1 ~ 600 \u79D2",
            trigger: "blur"
          }
        ],
        healthCheckSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u5065\u5EB7\u89C2\u5BDF\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 300,
            message: "\u5065\u5EB7\u89C2\u5BDF\u65F6\u95F4\u8303\u56F4 1 ~ 300 \u79D2",
            trigger: "blur"
          }
        ],
        healthCheckUrl: [
          {
            validator: (n, e, o) => {
              if (P.value !== "Http") {
                o();
                return;
              }
              const i = e != null ? e : "";
              if (!i.trim()) {
                o(new Error("HTTP \u63A2\u6D3B\u6A21\u5F0F\u4E0B\u5FC5\u987B\u586B\u5199\u63A2\u6D3B URL"));
                return;
              }
              if (N(i)) {
                o(new Error("\u63A2\u6D3B URL \u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const u = i.trim();
              if (/\s/.test(u)) {
                o(new Error("\u63A2\u6D3B URL \u4E0D\u80FD\u5305\u542B\u7A7A\u767D\u5B57\u7B26"));
                return;
              }
              if (u.length > 500) {
                o(new Error("\u63A2\u6D3B URL \u957F\u5EA6\u4E0D\u80FD\u8D85\u8FC7 500 \u5B57\u7B26"));
                return;
              }
              try {
                const h = new URL(u);
                if (h.protocol !== "http:" && h.protocol !== "https:") {
                  o(new Error("\u4EC5\u5141\u8BB8 http:// \u6216 https:// \u534F\u8BAE"));
                  return;
                }
              } catch (e2) {
                o(new Error("\u8BF7\u8F93\u5165\u5408\u6CD5\u7684\u7EDD\u5BF9 URL\uFF08\u5982 http://127.0.0.1:5000/health\uFF09"));
                return;
              }
              o();
            },
            trigger: "blur"
          }
        ],
        healthCheckTcpHost: [
          {
            validator: (n, e, o) => {
              if (P.value !== "Tcp") {
                o();
                return;
              }
              const i = e != null ? e : "";
              if (!i.trim()) {
                o();
                return;
              }
              if (N(i) || /\s/.test(i.trim())) {
                o(new Error("TCP \u63A2\u6D3B\u4E3B\u673A\u4E0D\u80FD\u5305\u542B\u7A7A\u767D\u6216\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              if (i.trim().length > 128) {
                o(new Error("TCP \u63A2\u6D3B\u4E3B\u673A\u957F\u5EA6\u4E0D\u80FD\u8D85\u8FC7 128 \u5B57\u7B26"));
                return;
              }
              o();
            },
            trigger: "blur"
          }
        ],
        healthCheckTcpPort: [
          {
            validator: (n, e, o) => {
              if (P.value !== "Tcp") {
                o();
                return;
              }
              if (e == null || !Number.isInteger(e) || e < 1 || e > 65535) {
                o(new Error("TCP \u63A2\u6D3B\u7AEF\u53E3\u5FC5\u586B\uFF0C\u8303\u56F4 1 ~ 65535"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        healthCheckTimeoutSeconds: [
          {
            validator: (n, e, o) => {
              if (!W.value) {
                o();
                return;
              }
              if (e == null || e < 1 || e > 30) {
                o(new Error("\u5355\u6B21\u63A2\u6D3B\u8D85\u65F6\u8303\u56F4 1 ~ 30 \u79D2"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        healthCheckExpectedStatusCode: [
          {
            validator: (n, e, o) => {
              if (P.value !== "Http" || e == null) {
                o();
                return;
              }
              if (!Number.isInteger(e) || e < 100 || e > 599) {
                o(new Error("\u9884\u671F HTTP \u72B6\u6001\u7801\u8303\u56F4 100 ~ 599\uFF08\u7559\u7A7A\u9ED8\u8BA4\u4EFB\u610F 2xx\uFF09"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        maxBackupsToKeep: [
          {
            validator: (n, e, o) => {
              if (e == null) {
                o();
                return;
              }
              if (!Number.isInteger(e) || e < 1 || e > 1e3) {
                o(new Error("\u4FDD\u7559\u5907\u4EFD\u4E0A\u9650\u8303\u56F4 1 ~ 1000\uFF08\u7559\u7A7A\u7EE7\u627F\u5168\u5C40\u914D\u7F6E\uFF09"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        restartDelayMs: [
          {
            validator: (n, e, o) => {
              if (f.value) {
                o();
                return;
              }
              if (e == null || e < 0 || e > 3e5) {
                o(new Error("\u91CD\u542F\u9000\u907F\u5EF6\u8FDF\u8303\u56F4 0 ~ 300000 \u6BEB\u79D2"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        throttleSeconds: [
          {
            validator: (n, e, o) => {
              if (f.value) {
                o();
                return;
              }
              if (e == null || e < 0 || e > 3600) {
                o(new Error("\u5F02\u5E38\u8282\u6D41\u79D2\u6570\u8303\u56F4 0 ~ 3600 \u79D2"));
                return;
              }
              o();
            },
            trigger: [
              "blur",
              "change"
            ]
          }
        ],
        environmentVariables: [
          {
            validator: (n, e, o) => {
              var _a, _b;
              if (f.value || !e || e.length === 0) {
                o();
                return;
              }
              if (e.length > 100) {
                o(new Error("\u5355\u670D\u52A1\u73AF\u5883\u53D8\u91CF\u6570\u91CF\u4E0D\u80FD\u8D85\u8FC7 100 \u6761"));
                return;
              }
              const i = /* @__PURE__ */ new Set();
              for (let u = 0; u < e.length; u++) {
                const h = e[u], c = (_a = h.key) != null ? _a : "", p = (_b = h.value) != null ? _b : "";
                if (!c || !ae.test(c)) {
                  o(new Error(`\u7B2C ${u + 1} \u6761\u73AF\u5883\u53D8\u91CF\u540D\u300C${c || "(\u7A7A)"}\u300D\u683C\u5F0F\u4E0D\u5408\u6CD5\uFF1A\u987B\u4EE5\u5B57\u6BCD\u6216\u4E0B\u5212\u7EBF\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u4E0D\u542B\u7B49\u53F7\u6216\u7A7A\u683C`));
                  return;
                }
                const b = c.toLowerCase();
                if (i.has(b)) {
                  o(new Error(`\u73AF\u5883\u53D8\u91CF\u540D\u300C${c}\u300D\u91CD\u590D\uFF08\u4E0D\u533A\u5206\u5927\u5C0F\u5199\uFF09`));
                  return;
                }
                if (i.add(b), p.length > 4096) {
                  o(new Error(`\u73AF\u5883\u53D8\u91CF\u300C${c}\u300D\u7684\u503C\u957F\u5EA6\u4E0D\u80FD\u8D85\u8FC7 4096 \u5B57\u7B26`));
                  return;
                }
                if (N(p)) {
                  o(new Error(`\u73AF\u5883\u53D8\u91CF\u300C${c}\u300D\u7684\u503C\u4E0D\u80FD\u5305\u542B\u6362\u884C\u6216\u63A7\u5236\u5B57\u7B26`));
                  return;
                }
              }
              o();
            },
            trigger: "change"
          }
        ]
      }, de = R(() => `${(t.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stdout.log`), pe = R(() => `${(t.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stderr.log`), ce = R(() => {
        var _a, _b, _c;
        if (z.value === "directory") return ((_a = t.value.workDirectory) == null ? void 0 : _a.trim()) || "";
        if ((_b = t.value.workDirectory) == null ? void 0 : _b.trim()) return t.value.workDirectory.trim();
        const n = ((_c = t.value.executablePath) == null ? void 0 : _c.trim()) || "", e = Math.max(n.lastIndexOf("\\"), n.lastIndexOf("/"));
        return e > 0 ? n.slice(0, e) : "";
      });
      function X(n) {
        z.value = n, B.value = true;
      }
      function me(n) {
        var _a, _b, _c, _d;
        if (z.value === "directory") t.value.workDirectory = n, w.value = [], S.value = "", (_a = V.value) == null ? void 0 : _a.clearValidate("workDirectory");
        else if (t.value.executablePath = n, (_b = V.value) == null ? void 0 : _b.clearValidate("executablePath"), !((_c = t.value.workDirectory) == null ? void 0 : _c.trim())) {
          const e = Math.max(n.lastIndexOf("\\"), n.lastIndexOf("/"));
          if (e > 0) {
            const o = n.slice(0, e);
            t.value.workDirectory = /^[A-Za-z]:$/.test(o) ? `${o}\\` : o, (_d = V.value) == null ? void 0 : _d.clearValidate("workDirectory");
          }
        }
      }
      function G(n) {
        return n === "DotNetAppHost" ? {
          label: ".NET AppHost",
          type: "success"
        } : n === "DotNetDll" ? {
          label: ".NET DLL",
          type: "primary"
        } : {
          label: "Native EXE",
          type: "info"
        };
      }
      function ve(n) {
        var _a;
        t.value.executablePath = n.executablePath, t.value.arguments = n.arguments || "", (_a = V.value) == null ? void 0 : _a.clearValidate("executablePath"), $(`\u5DF2\u586B\u5165\u542F\u52A8\u7A0B\u5E8F\uFF1A${n.executablePath}${n.arguments ? ` ${n.arguments}` : ""}`, {
          type: "success"
        });
      }
      function fe() {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2, _f;
          const n = (_a = t.value.workDirectory) == null ? void 0 : _a.trim();
          if (!n) {
            $("\u8BF7\u5148\u9009\u62E9\u6216\u586B\u5199\u300C\u5DE5\u4F5C\u76EE\u5F55\u300D\u540E\u518D\u81EA\u52A8\u8BC6\u522B\u542F\u52A8\u7A0B\u5E8F", {
              type: "warning"
            });
            return;
          }
          K.value = true, S.value = "";
          try {
            const o = (yield Ae(n)).data;
            if (!o.directoryExists) {
              w.value = [], M.value = "warning", S.value = `\u76EE\u5F55\u4E0D\u5B58\u5728\uFF1A${o.workDirectory}`;
              return;
            }
            if (w.value = o.candidates || [], w.value.length === 0) {
              M.value = "warning", S.value = `\u5DF2\u626B\u63CF ${o.scannedFileCount} \u4E2A\u6587\u4EF6\uFF0C\u672A\u8BC6\u522B\u5230\u5E38\u89C1\u53EF\u6267\u884C\u7A0B\u5E8F\uFF0C\u8BF7\u624B\u52A8\u586B\u5199\u6216\u9009\u62E9\u4E3B\u7A0B\u5E8F\u3002`;
              return;
            }
            M.value = "success";
            const i = o.isTruncated ? "\uFF08\u5DF2\u8FBE 2000 \u6587\u4EF6\u626B\u63CF\u4E0A\u9650\uFF0C\u4EC5\u5C55\u793A\u524D\u5E8F\u5019\u9009\uFF09" : "";
            S.value = `\u5DF2\u626B\u63CF ${o.scannedFileCount} \u4E2A\u6587\u4EF6\uFF0C\u8BC6\u522B\u5230 ${w.value.length} \u4E2A\u5019\u9009\u542F\u52A8\u7A0B\u5E8F${i}\uFF0C\u70B9\u51FB\u4E0B\u65B9\u6761\u76EE\u5373\u53EF\u4E00\u952E\u586B\u5145\u3002`;
          } catch (e) {
            w.value = [], M.value = "warning", S.value = ((_d = (_c = (_b = e == null ? void 0 : e.response) == null ? void 0 : _b.data) == null ? void 0 : _c.error) == null ? void 0 : _d.message) || ((_f = (_e2 = e == null ? void 0 : e.response) == null ? void 0 : _e2.data) == null ? void 0 : _f.message) || (e == null ? void 0 : e.message) || "\u626B\u63CF\u5DE5\u4F5C\u76EE\u5F55\u5931\u8D25";
          } finally {
            K.value = false;
          }
        });
      }
      function j() {
        const n = L.value.trim();
        n && (t.value.preservePatterns.includes(n) || t.value.preservePatterns.push(n), L.value = "");
      }
      function he(n) {
        t.value.preservePatterns = t.value.preservePatterns.filter((e) => e !== n);
      }
      function _e() {
        t.value.preservePatterns = [
          ...$e
        ];
      }
      function ge() {
        var _a;
        if (!O.serviceId && !((_a = t.value.workDirectory) == null ? void 0 : _a.trim())) {
          $("\u8BF7\u5148\u9009\u62E9\u6216\u586B\u5199\u300C\u5DE5\u4F5C\u76EE\u5F55\u300D\uFF0C\u518D\u4ECE\u7A0B\u5E8F\u76EE\u5F55\u4E2D\u9009\u62E9\u4E0D\u66FF\u6362\u7684\u6587\u4EF6\u6216\u6587\u4EF6\u5939", {
            type: "warning"
          });
          return;
        }
        F.value = true;
      }
      function be(n) {
        t.value.preservePatterns = n;
      }
      function ye(n) {
        var _a, _b;
        n === "Tcp" && !((_a = t.value.healthCheckTcpHost) == null ? void 0 : _a.trim()) && (t.value.healthCheckTcpHost = "127.0.0.1"), n !== "None" && !t.value.healthCheckTimeoutSeconds && (t.value.healthCheckTimeoutSeconds = 5), (_b = V.value) == null ? void 0 : _b.clearValidate([
          "healthCheckUrl",
          "healthCheckTcpHost",
          "healthCheckTcpPort",
          "healthCheckTimeoutSeconds",
          "healthCheckExpectedStatusCode"
        ]);
      }
      function Ve() {
        if (t.value.environmentVariables || (t.value.environmentVariables = []), t.value.environmentVariables.length >= 100) {
          $("\u5355\u670D\u52A1\u73AF\u5883\u53D8\u91CF\u4E0A\u9650\u4E3A 100 \u6761", {
            type: "warning"
          });
          return;
        }
        t.value.environmentVariables.push({
          key: "",
          value: ""
        });
      }
      function xe(n) {
        var _a, _b;
        (_a = t.value.environmentVariables) == null ? void 0 : _a.splice(n, 1), (_b = V.value) == null ? void 0 : _b.validateField("environmentVariables").catch(() => {
        });
      }
      function ke(n) {
        var _a;
        if (t.value.environmentVariables || (t.value.environmentVariables = []), t.value.environmentVariables.some((o) => o.key.trim().toLowerCase() === n.key.toLowerCase())) {
          $(`\u73AF\u5883\u53D8\u91CF\u300C${n.key}\u300D\u5DF2\u5B58\u5728`, {
            type: "warning"
          });
          return;
        }
        if (t.value.environmentVariables.length >= 100) {
          $("\u5355\u670D\u52A1\u73AF\u5883\u53D8\u91CF\u4E0A\u9650\u4E3A 100 \u6761", {
            type: "warning"
          });
          return;
        }
        t.value.environmentVariables.push({
          key: n.key,
          value: n.value
        }), (_a = V.value) == null ? void 0 : _a.validateField("environmentVariables").catch(() => {
        });
      }
      function we() {
        return V.value;
      }
      return te({
        getRef: we
      }), (n, e) => {
        const o = _("el-radio-button"), i = _("el-radio-group"), u = _("el-form-item"), h = _("el-tooltip"), c = _("el-input"), p = _("el-col"), b = _("el-row"), x = _("el-button"), Z = _("el-tag"), E = _("el-input-number"), Q = _("el-switch"), Y = _("el-option"), J = _("el-select"), Ce = _("el-form");
        return d(), D(Ce, {
          ref_key: "ruleFormRef",
          ref: V,
          model: t.value,
          rules: ie,
          "label-width": "108px",
          class: "keeper-service-form"
        }, {
          default: r(() => [
            s("div", Ie, [
              Me,
              l(u, {
                label: "\u6258\u7BA1\u6A21\u5F0F",
                prop: "deployMode"
              }, {
                default: r(() => [
                  l(i, {
                    modelValue: t.value.deployMode,
                    "onUpdate:modelValue": e[0] || (e[0] = (a) => t.value.deployMode = a),
                    disabled: n.disableServiceName
                  }, {
                    default: r(() => [
                      l(o, {
                        value: "WindowsService"
                      }, {
                        default: r(() => [
                          m(" Windows \u670D\u52A1 (NSSM) ")
                        ]),
                        _: 1
                      }),
                      l(o, {
                        value: "WebDirectory"
                      }, {
                        default: r(() => [
                          m(" Web / \u76EE\u5F55\u53D1\u5E03 (\u4EC5\u66FF\u6362\u6587\u4EF6) ")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue",
                    "disabled"
                  ]),
                  s("span", He, k(f.value ? "\u9002\u7528\u4E8E\u524D\u7AEF\u9759\u6001\u7AD9\u70B9 / IIS / Nginx \u76EE\u5F55\uFF0C\u53D1\u5E03\u65F6\u4EC5\u5907\u4EFD\u5E76\u66FF\u6362\u6587\u4EF6\uFF0C\u65E0\u9700\u542F\u505C\u670D\u52A1" : "\u57FA\u4E8E NSSM \u6258\u7BA1\u540E\u53F0\u7A0B\u5E8F\uFF0C\u652F\u6301\u5B89\u88C5\u3001\u542F\u505C\u3001\u76D1\u63A7\u4E0E\u5B8C\u6574\u5347\u7EA7"), 1)
                ]),
                _: 1
              }),
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        prop: "serviceName"
                      }, {
                        label: r(() => [
                          s("span", Le, [
                            ze,
                            l(h, {
                              content: "2~64 \u4F4D\uFF0C\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)\uFF1B\u5DF2\u5B89\u88C5\u670D\u52A1\u4E0D\u53EF\u6539\u540D",
                              placement: "top"
                            }, {
                              default: r(() => [
                                Oe
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          l(c, {
                            modelValue: t.value.serviceName,
                            "onUpdate:modelValue": e[1] || (e[1] = (a) => t.value.serviceName = a),
                            placeholder: "\u4F8B\u5982\uFF1ASatelliteIoT",
                            disabled: n.disableServiceName,
                            clearable: ""
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u5C55\u793A\u540D\u79F0",
                        prop: "displayName"
                      }, {
                        default: r(() => [
                          l(c, {
                            modelValue: t.value.displayName,
                            "onUpdate:modelValue": e[2] || (e[2] = (a) => t.value.displayName = a),
                            placeholder: "\u4F8B\u5982\uFF1A\u536B\u661F\u7269\u8054\u7F51\u5E73\u53F0\u670D\u52A1",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u5F53\u524D\u7248\u672C",
                        prop: "currentVersion"
                      }, {
                        default: r(() => [
                          l(c, {
                            modelValue: t.value.currentVersion,
                            "onUpdate:modelValue": e[3] || (e[3] = (a) => t.value.currentVersion = a),
                            placeholder: "\u4F8B\u5982\uFF1Av1.0.0\uFF08\u53EF\u9009\uFF09",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u670D\u52A1\u63CF\u8FF0",
                        prop: "description"
                      }, {
                        default: r(() => [
                          l(c, {
                            modelValue: t.value.description,
                            "onUpdate:modelValue": e[4] || (e[4] = (a) => t.value.description = a),
                            placeholder: "\u7B80\u8FF0\u8BE5\u670D\u52A1\u804C\u8D23\uFF08\u53EF\u9009\uFF09",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              })
            ]),
            s("div", Fe, [
              s("div", Be, [
                s("span", We, k(f.value ? "\u53D1\u5E03\u76EE\u5F55\u914D\u7F6E" : "\u8FDB\u7A0B\u4E0E\u8DEF\u5F84\u914D\u7F6E"), 1),
                s("span", Ke, k(f.value ? "\u9009\u62E9\u9700\u8981\u53D1\u5E03\u66FF\u6362\u6587\u4EF6\u7684\u76EE\u6807\u76EE\u5F55" : "\u652F\u6301\u76F4\u63A5\u6D4F\u89C8\u670D\u52A1\u5668\u76EE\u5F55\u5E76\u9009\u62E9\u53EF\u6267\u884C\u7A0B\u5E8F"), 1)
              ]),
              l(u, {
                label: f.value ? "\u76EE\u6807\u53D1\u5E03\u76EE\u5F55" : "\u5DE5\u4F5C\u76EE\u5F55",
                prop: "workDirectory"
              }, {
                default: r(() => [
                  s("div", qe, [
                    s("div", Ze, [
                      l(c, {
                        modelValue: t.value.workDirectory,
                        "onUpdate:modelValue": e[6] || (e[6] = (a) => t.value.workDirectory = a),
                        placeholder: f.value ? "\u4F8B\u5982\uFF1AD:\\WebSites\\MyPortal" : "\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT",
                        clearable: "",
                        class: "flex-1"
                      }, {
                        append: r(() => [
                          l(x, {
                            onClick: e[5] || (e[5] = (a) => X("directory"))
                          }, {
                            default: r(() => [
                              m(" \u9009\u62E9\u76EE\u5F55 ")
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }, 8, [
                        "modelValue",
                        "placeholder"
                      ]),
                      f.value ? y("", true) : (d(), D(x, {
                        key: 0,
                        type: "primary",
                        plain: "",
                        loading: K.value,
                        onClick: fe
                      }, {
                        default: r(() => [
                          m(" \u81EA\u52A8\u8BC6\u522B\u542F\u52A8\u7A0B\u5E8F ")
                        ]),
                        _: 1
                      }, 8, [
                        "loading"
                      ]))
                    ]),
                    !f.value && (S.value || w.value.length > 0) ? (d(), v("div", Xe, [
                      s("div", {
                        class: ee([
                          "flex items-center justify-between gap-2",
                          M.value === "success" ? "text-green-600 dark:text-green-400" : "text-amber-600 dark:text-amber-400"
                        ])
                      }, [
                        s("span", null, k(S.value), 1),
                        l(x, {
                          link: "",
                          size: "small",
                          type: "info",
                          onClick: e[7] || (e[7] = (a) => {
                            w.value = [], S.value = "";
                          })
                        }, {
                          default: r(() => [
                            m(" \u6536\u8D77 ")
                          ]),
                          _: 1
                        })
                      ], 2),
                      w.value.length > 0 ? (d(), v("div", Ge, [
                        (d(true), v(T, null, A(w.value, (a) => (d(), v("div", {
                          key: `${a.kind}:${a.relativePath}`,
                          class: "flex items-center justify-between gap-2 px-2.5 py-1.5 rounded border border-gray-200 dark:border-gray-700 hover:border-blue-400 hover:bg-blue-50/50 dark:hover:bg-blue-900/20 cursor-pointer transition-colors",
                          onClick: (H) => ve(a)
                        }, [
                          s("div", Qe, [
                            s("div", Ye, [
                              a.isRecommended ? (d(), D(Z, {
                                key: 0,
                                size: "small",
                                type: "success",
                                effect: "dark"
                              }, {
                                default: r(() => [
                                  m(" \u63A8\u8350 ")
                                ]),
                                _: 1
                              })) : y("", true),
                              l(Z, {
                                size: "small",
                                type: G(a.kind).type,
                                effect: "plain"
                              }, {
                                default: r(() => [
                                  m(k(G(a.kind).label), 1)
                                ]),
                                _: 2
                              }, 1032, [
                                "type"
                              ]),
                              s("code", Je, k(a.executablePath), 1),
                              a.arguments ? (d(), v("code", et, k(a.arguments), 1)) : y("", true)
                            ]),
                            s("div", tt, k(a.reason), 1)
                          ]),
                          l(x, {
                            link: "",
                            type: "primary",
                            size: "small"
                          }, {
                            default: r(() => [
                              m("\u586B\u5165")
                            ]),
                            _: 1
                          })
                        ], 8, je))), 128))
                      ])) : y("", true)
                    ])) : y("", true)
                  ])
                ]),
                _: 1
              }, 8, [
                "label"
              ]),
              f.value ? y("", true) : (d(), v(T, {
                key: 0
              }, [
                l(u, {
                  label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
                  prop: "executablePath"
                }, {
                  default: r(() => [
                    l(c, {
                      modelValue: t.value.executablePath,
                      "onUpdate:modelValue": e[9] || (e[9] = (a) => t.value.executablePath = a),
                      placeholder: "\u7EDD\u5BF9\u8DEF\u5F84\u6216\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT\\App.exe",
                      clearable: ""
                    }, {
                      append: r(() => [
                        l(x, {
                          onClick: e[8] || (e[8] = (a) => X("executable"))
                        }, {
                          default: r(() => [
                            m(" \u9009\u62E9\u7A0B\u5E8F ")
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                l(u, {
                  label: "\u542F\u52A8\u53C2\u6570",
                  prop: "arguments"
                }, {
                  default: r(() => [
                    l(c, {
                      modelValue: t.value.arguments,
                      "onUpdate:modelValue": e[10] || (e[10] = (a) => t.value.arguments = a),
                      placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982\uFF1A--urls http://0.0.0.0:5000",
                      clearable: ""
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                l(b, {
                  gutter: 16
                }, {
                  default: r(() => [
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7",
                          prop: "stdoutLogPath"
                        }, {
                          default: r(() => [
                            l(c, {
                              modelValue: t.value.stdoutLogPath,
                              "onUpdate:modelValue": e[11] || (e[11] = (a) => t.value.stdoutLogPath = a),
                              placeholder: `\u9ED8\u8BA4\uFF1A${de.value}`,
                              clearable: ""
                            }, null, 8, [
                              "modelValue",
                              "placeholder"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7",
                          prop: "stderrLogPath"
                        }, {
                          default: r(() => [
                            l(c, {
                              modelValue: t.value.stderrLogPath,
                              "onUpdate:modelValue": e[12] || (e[12] = (a) => t.value.stderrLogPath = a),
                              placeholder: `\u9ED8\u8BA4\uFF1A${pe.value}`,
                              clearable: ""
                            }, null, 8, [
                              "modelValue",
                              "placeholder"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                lt
              ], 64))
            ]),
            s("div", at, [
              rt,
              l(u, {
                label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
              }, {
                default: r(() => [
                  s("div", ot, [
                    s("div", nt, [
                      l(x, {
                        size: "small",
                        type: "primary",
                        onClick: ge
                      }, {
                        default: r(() => [
                          m(" \u4ECE\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9 ")
                        ]),
                        _: 1
                      }),
                      l(x, {
                        size: "small",
                        plain: "",
                        onClick: _e
                      }, {
                        default: r(() => [
                          m(" \u6062\u590D\u9ED8\u8BA4 ")
                        ]),
                        _: 1
                      })
                    ]),
                    s("div", st, [
                      (d(true), v(T, null, A(t.value.preservePatterns, (a) => (d(), D(Z, {
                        key: a,
                        size: "small",
                        closable: "",
                        onClose: (H) => he(a)
                      }, {
                        default: r(() => [
                          m(k(a), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClose"
                      ]))), 128)),
                      t.value.preservePatterns.length ? y("", true) : (d(), v("span", ut, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                    ]),
                    s("div", it, [
                      l(c, {
                        modelValue: L.value,
                        "onUpdate:modelValue": e[13] || (e[13] = (a) => L.value = a),
                        size: "small",
                        placeholder: "\u53EF\u9009\uFF1A\u624B\u52A8\u8865\u5145\u901A\u914D\u89C4\u5219\uFF0C\u4F8B\u5982 **/*.pfx\u3001config/*.json\uFF0C\u6309\u56DE\u8F66\u6DFB\u52A0",
                        onKeyup: Ee(Te(j, [
                          "prevent"
                        ]), [
                          "enter"
                        ])
                      }, null, 8, [
                        "modelValue",
                        "onKeyup"
                      ]),
                      l(x, {
                        size: "small",
                        plain: "",
                        onClick: j
                      }, {
                        default: r(() => [
                          m(" \u6DFB\u52A0 ")
                        ]),
                        _: 1
                      })
                    ])
                  ])
                ]),
                _: 1
              }),
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  f.value ? y("", true) : (d(), D(p, {
                    key: 0,
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u505C\u670D\u8D85\u65F6(\u79D2)",
                        prop: "stopTimeoutSeconds"
                      }, {
                        default: r(() => [
                          l(E, {
                            modelValue: t.value.stopTimeoutSeconds,
                            "onUpdate:modelValue": e[14] || (e[14] = (a) => t.value.stopTimeoutSeconds = a),
                            min: 1,
                            max: 600,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })),
                  !f.value || W.value ? (d(), D(p, {
                    key: 1,
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)",
                        prop: "healthCheckSeconds"
                      }, {
                        default: r(() => [
                          l(E, {
                            modelValue: t.value.healthCheckSeconds,
                            "onUpdate:modelValue": e[15] || (e[15] = (a) => t.value.healthCheckSeconds = a),
                            min: 1,
                            max: 300,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })) : y("", true),
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        prop: "maxBackupsToKeep"
                      }, {
                        label: r(() => [
                          s("span", dt, [
                            pt,
                            l(h, {
                              content: "\u5355\u670D\u52A1\u65E5\u671F\u5907\u4EFD\u6700\u5927\u4FDD\u7559\u4EFD\u6570\uFF081~1000\uFF09\uFF0C\u7559\u7A7A\u65F6\u7EE7\u627F\u5168\u5C40 Retention.MaxBackupsPerService \u914D\u7F6E",
                              placement: "top"
                            }, {
                              default: r(() => [
                                ct
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          l(E, {
                            modelValue: t.value.maxBackupsToKeep,
                            "onUpdate:modelValue": e[16] || (e[16] = (a) => t.value.maxBackupsToKeep = a),
                            min: 1,
                            max: 1e3,
                            "value-on-clear": null,
                            placeholder: "\u7559\u7A7A\u7EE7\u627F\u5168\u5C40",
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA",
                        prop: "autoRollbackOnFail",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          l(Q, {
                            modelValue: t.value.autoRollbackOnFail,
                            "onUpdate:modelValue": e[17] || (e[17] = (a) => t.value.autoRollbackOnFail = a),
                            "inline-prompt": "",
                            "active-text": "\u5F00\u542F",
                            "inactive-text": "\u5173\u95ED"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  !f.value || W.value ? (d(), D(p, {
                    key: 0,
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7",
                        prop: "monitorEnabled",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          l(Q, {
                            modelValue: t.value.monitorEnabled,
                            "onUpdate:modelValue": e[18] || (e[18] = (a) => t.value.monitorEnabled = a),
                            "inline-prompt": "",
                            "active-text": "\u5F00\u542F",
                            "inactive-text": "\u5173\u95ED"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })) : y("", true)
                ]),
                _: 1
              })
            ]),
            s("div", {
              class: ee([
                "form-section",
                {
                  "mb-0": f.value
                }
              ])
            }, [
              mt,
              l(u, {
                label: "\u63A2\u6D3B\u65B9\u5F0F",
                prop: "healthCheckType"
              }, {
                default: r(() => [
                  l(i, {
                    modelValue: t.value.healthCheckType,
                    "onUpdate:modelValue": e[19] || (e[19] = (a) => t.value.healthCheckType = a),
                    onChange: e[20] || (e[20] = (a) => ye(a))
                  }, {
                    default: r(() => [
                      l(o, {
                        value: "None"
                      }, {
                        default: r(() => [
                          m("\u5173\u95ED")
                        ]),
                        _: 1
                      }),
                      l(o, {
                        value: "Http"
                      }, {
                        default: r(() => [
                          m("HTTP \u63A2\u6D3B")
                        ]),
                        _: 1
                      }),
                      l(o, {
                        value: "Tcp"
                      }, {
                        default: r(() => [
                          m("TCP \u63A2\u6D3B")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              P.value === "Http" ? (d(), v(T, {
                key: 0
              }, [
                l(u, {
                  label: "\u63A2\u6D3B URL",
                  prop: "healthCheckUrl"
                }, {
                  default: r(() => [
                    l(c, {
                      modelValue: t.value.healthCheckUrl,
                      "onUpdate:modelValue": e[21] || (e[21] = (a) => t.value.healthCheckUrl = a),
                      placeholder: "\u4F8B\u5982\uFF1Ahttp://127.0.0.1:5000/health\uFF08\u4EC5\u652F\u6301 http:// \u6216 https://\uFF09",
                      clearable: ""
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                l(b, {
                  gutter: 16
                }, {
                  default: r(() => [
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u5355\u6B21\u8D85\u65F6(\u79D2)",
                          prop: "healthCheckTimeoutSeconds",
                          class: "!mb-0"
                        }, {
                          default: r(() => [
                            l(E, {
                              modelValue: t.value.healthCheckTimeoutSeconds,
                              "onUpdate:modelValue": e[22] || (e[22] = (a) => t.value.healthCheckTimeoutSeconds = a),
                              min: 1,
                              max: 30,
                              "controls-position": "right",
                              class: "!w-full"
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u9884\u671F\u72B6\u6001\u7801",
                          prop: "healthCheckExpectedStatusCode",
                          class: "!mb-0"
                        }, {
                          default: r(() => [
                            l(E, {
                              modelValue: t.value.healthCheckExpectedStatusCode,
                              "onUpdate:modelValue": e[23] || (e[23] = (a) => t.value.healthCheckExpectedStatusCode = a),
                              min: 100,
                              max: 599,
                              "value-on-clear": null,
                              placeholder: "\u7559\u7A7A\u9ED8\u8BA4\u4EFB\u610F 2xx",
                              "controls-position": "right",
                              class: "!w-full"
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ], 64)) : P.value === "Tcp" ? (d(), v(T, {
                key: 1
              }, [
                l(b, {
                  gutter: 16
                }, {
                  default: r(() => [
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u63A2\u6D3B\u4E3B\u673A",
                          prop: "healthCheckTcpHost"
                        }, {
                          default: r(() => [
                            l(c, {
                              modelValue: t.value.healthCheckTcpHost,
                              "onUpdate:modelValue": e[24] || (e[24] = (a) => t.value.healthCheckTcpHost = a),
                              placeholder: "\u9ED8\u8BA4 127.0.0.1",
                              clearable: ""
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u63A2\u6D3B\u7AEF\u53E3",
                          prop: "healthCheckTcpPort"
                        }, {
                          default: r(() => [
                            l(E, {
                              modelValue: t.value.healthCheckTcpPort,
                              "onUpdate:modelValue": e[25] || (e[25] = (a) => t.value.healthCheckTcpPort = a),
                              min: 1,
                              max: 65535,
                              "value-on-clear": null,
                              placeholder: "1 ~ 65535",
                              "controls-position": "right",
                              class: "!w-full"
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                l(b, {
                  gutter: 16
                }, {
                  default: r(() => [
                    l(p, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(u, {
                          label: "\u5355\u6B21\u8D85\u65F6(\u79D2)",
                          prop: "healthCheckTimeoutSeconds",
                          class: "!mb-0"
                        }, {
                          default: r(() => [
                            l(E, {
                              modelValue: t.value.healthCheckTimeoutSeconds,
                              "onUpdate:modelValue": e[26] || (e[26] = (a) => t.value.healthCheckTimeoutSeconds = a),
                              min: 1,
                              max: 30,
                              "controls-position": "right",
                              class: "!w-full"
                            }, null, 8, [
                              "modelValue"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                })
              ], 64)) : y("", true)
            ], 2),
            f.value ? y("", true) : (d(), v("div", vt, [
              ft,
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u542F\u52A8\u7C7B\u578B",
                        prop: "startMode"
                      }, {
                        default: r(() => [
                          l(J, {
                            modelValue: t.value.startMode,
                            "onUpdate:modelValue": e[27] || (e[27] = (a) => t.value.startMode = a),
                            class: "!w-full"
                          }, {
                            default: r(() => [
                              (d(), v(T, null, A(ne, (a) => l(Y, {
                                key: a.value,
                                label: a.label,
                                value: a.value
                              }, null, 8, [
                                "label",
                                "value"
                              ])), 64))
                            ]),
                            _: 1
                          }, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        label: "\u5D29\u6E83\u9000\u51FA\u52A8\u4F5C",
                        prop: "exitAction"
                      }, {
                        default: r(() => [
                          l(J, {
                            modelValue: t.value.exitAction,
                            "onUpdate:modelValue": e[28] || (e[28] = (a) => t.value.exitAction = a),
                            class: "!w-full"
                          }, {
                            default: r(() => [
                              (d(), v(T, null, A(se, (a) => l(Y, {
                                key: a.value,
                                label: a.label,
                                value: a.value
                              }, null, 8, [
                                "label",
                                "value"
                              ])), 64))
                            ]),
                            _: 1
                          }, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              l(b, {
                gutter: 16
              }, {
                default: r(() => [
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        prop: "restartDelayMs"
                      }, {
                        label: r(() => [
                          s("span", ht, [
                            _t,
                            l(h, {
                              content: "\u5BF9\u5E94 NSSM AppRestartDelay\uFF0C\u8FDB\u7A0B\u5D29\u6E83\u9000\u51FA\u540E\u7B49\u5F85\u591A\u5C11\u6BEB\u79D2\u518D\u81EA\u52A8\u62C9\u8D77\uFF080~300000\uFF09",
                              placement: "top"
                            }, {
                              default: r(() => [
                                gt
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          l(E, {
                            modelValue: t.value.restartDelayMs,
                            "onUpdate:modelValue": e[29] || (e[29] = (a) => t.value.restartDelayMs = a),
                            min: 0,
                            max: 3e5,
                            step: 1e3,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  l(p, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(u, {
                        prop: "throttleSeconds"
                      }, {
                        label: r(() => [
                          s("span", bt, [
                            yt,
                            l(h, {
                              content: "\u5BF9\u5E94 NSSM AppThrottle\uFF08\u540E\u7AEF\u81EA\u52A8\u6362\u7B97\u6BEB\u79D2\uFF09\uFF0C\u8FDB\u7A0B\u6301\u7EED\u8FD0\u884C\u4E0D\u6EE1\u6B64\u65F6\u957F\u5373\u5D29\u6E83\u5C06\u89E6\u53D1\u6307\u6570\u9000\u907F\uFF080~3600\uFF09",
                              placement: "top"
                            }, {
                              default: r(() => [
                                Vt
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          l(E, {
                            modelValue: t.value.throttleSeconds,
                            "onUpdate:modelValue": e[30] || (e[30] = (a) => t.value.throttleSeconds = a),
                            min: 0,
                            max: 3600,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              l(u, {
                label: "\u73AF\u5883\u53D8\u91CF",
                prop: "environmentVariables",
                class: "!mb-0"
              }, {
                default: r(() => {
                  var _a;
                  return [
                    s("div", xt, [
                      s("div", kt, [
                        l(x, {
                          size: "small",
                          type: "primary",
                          plain: "",
                          onClick: Ve
                        }, {
                          default: r(() => [
                            m(" + \u6DFB\u52A0\u73AF\u5883\u53D8\u91CF ")
                          ]),
                          _: 1
                        }),
                        (d(), v(T, null, A(ue, (a) => l(x, {
                          key: a.key,
                          size: "small",
                          plain: "",
                          onClick: (H) => ke(a)
                        }, {
                          default: r(() => [
                            m(" + " + k(a.key) + "=" + k(a.value), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "onClick"
                        ])), 64))
                      ]),
                      ((_a = t.value.environmentVariables) == null ? void 0 : _a.length) ? (d(), v("div", Ct, [
                        (d(true), v(T, null, A(t.value.environmentVariables, (a, H) => (d(), v("div", {
                          key: H,
                          class: "flex items-center gap-2"
                        }, [
                          l(c, {
                            modelValue: a.key,
                            "onUpdate:modelValue": (U) => a.key = U,
                            size: "small",
                            placeholder: "\u53D8\u91CF\u540D\uFF08\u5982 ASPNETCORE_ENVIRONMENT\uFF09",
                            class: "!w-[240px]",
                            onInput: e[31] || (e[31] = (U) => {
                              var _a2;
                              return (_a2 = V.value) == null ? void 0 : _a2.validateField("environmentVariables").catch(() => {
                              });
                            })
                          }, null, 8, [
                            "modelValue",
                            "onUpdate:modelValue"
                          ]),
                          St,
                          l(c, {
                            modelValue: a.value,
                            "onUpdate:modelValue": (U) => a.value = U,
                            size: "small",
                            placeholder: "\u53D8\u91CF\u503C\uFF08\u4E0D\u542B\u6362\u884C/\u63A7\u5236\u5B57\u7B26\uFF09",
                            class: "flex-1",
                            onInput: e[32] || (e[32] = (U) => {
                              var _a2;
                              return (_a2 = V.value) == null ? void 0 : _a2.validateField("environmentVariables").catch(() => {
                              });
                            })
                          }, null, 8, [
                            "modelValue",
                            "onUpdate:modelValue"
                          ]),
                          l(x, {
                            link: "",
                            type: "danger",
                            size: "small",
                            onClick: (U) => xe(H)
                          }, {
                            default: r(() => [
                              m(" \u5220\u9664 ")
                            ]),
                            _: 2
                          }, 1032, [
                            "onClick"
                          ])
                        ]))), 128))
                      ])) : (d(), v("div", wt, " \u6682\u672A\u914D\u7F6E\u8FDB\u7A0B\u4E13\u5C5E\u73AF\u5883\u53D8\u91CF\uFF08\u5BF9\u5E94 NSSM AppEnvironmentExtra\uFF0C\u4E0A\u9650 100 \u6761\uFF09 "))
                    ])
                  ];
                }),
                _: 1
              })
            ])),
            l(Re, {
              visible: B.value,
              "onUpdate:visible": e[33] || (e[33] = (a) => B.value = a),
              mode: z.value,
              "initial-path": ce.value,
              onSelect: me
            }, null, 8, [
              "visible",
              "mode",
              "initial-path"
            ]),
            l(Ue, {
              visible: F.value,
              "onUpdate:visible": e[34] || (e[34] = (a) => F.value = a),
              "service-id": O.serviceId,
              "work-directory": t.value.workDirectory,
              "model-value": t.value.preservePatterns,
              onConfirm: be
            }, null, 8, [
              "visible",
              "service-id",
              "work-directory",
              "model-value"
            ])
          ]),
          _: 1
        }, 8, [
          "model"
        ]);
      };
    }
  });
  Rt = Ne(Et, [
    [
      "__scopeId",
      "data-v-54447daa"
    ]
  ]);
}));
export {
  __tla,
  Rt as default
};
